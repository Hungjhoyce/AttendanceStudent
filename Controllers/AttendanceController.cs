using AttendanceStudent.DTOs.AttendanceDTOs;
using AttendanceStudent.DTOs.StudentDTO;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AttendanceStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly UserManager<IdentityUser<Guid>> _userManager;
        private readonly IMapper _mapper;

        public AttendanceController(
            UnitWork unit,
            UserManager<IdentityUser<Guid>> userManager,
            IMapper mapper)
        {
            _unit = unit;
            _userManager = userManager;
            _mapper = mapper;
        }

        // ====================== RECORD ATTENDANCE ======================

        [Authorize(Roles = "Teacher")]
        [HttpPost("class/{ClassID:guid}")]
        [SwaggerOperation(Summary = "Record attendance for a class", Description = "Records attendance for a specific class.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance recorded successfully.")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid class ID or attendance data.")]
        public async Task<IActionResult> RecordAttendance(Guid ClassID, [FromBody] AttendanceDTO attendanceDTO)
        {
            if (attendanceDTO == null)
                return BadRequest("Attendance data is required.");

            // Lấy class theo Guid
            var Class = await _unit.Context.Classes
                .Include(c => c.TimeTable)
                .FirstOrDefaultAsync(c => c.ClassID == ClassID);

            if (Class == null)
                return BadRequest($"Class with ID {ClassID} not found.");

            if (Class.TimeTable == null)
                return BadRequest("Class is not associated with any TimeTable.");

            // Lấy teacher
            var teacher = await _unit.Context.Teachers
                .Include(t => t.Subject)
                .FirstOrDefaultAsync(t => t.Id == attendanceDTO.TeacherId);

            if (teacher == null)
                return BadRequest($"Teacher with ID {attendanceDTO.TeacherId} not found.");

            // Mapping student attendances
            var studentAttendances = new List<StudentAttendance>();
            foreach (var studentAttendanceDTO in attendanceDTO.Students)
            {
                var student = await _unit.Context.Students
                    .FirstOrDefaultAsync(s => s.Id == studentAttendanceDTO.StudentId);

                if (student == null)
                    return BadRequest($"Student with ID {studentAttendanceDTO.StudentId} not found.");

                var studentAttendance = new StudentAttendance
                {
                    Status = studentAttendanceDTO.Status,
                    StudentId = studentAttendanceDTO.StudentId
                };

                studentAttendances.Add(studentAttendance);
            }

            // Tạo bản ghi Attendance (dùng entity, không cần AutoMapper cho chỗ này)
            var attendance = new Attendance
            {
                DateAttendance = attendanceDTO.DateAttendance,
                Feedback = attendanceDTO.Feedback,
                TimeTableId = Class.TimeTable.TimeTableId,
                TeacherId = attendanceDTO.TeacherId,
                StudentsAttendance = studentAttendances
            };

            _unit.Context.Attendances.Add(attendance);
            await _unit.Context.SaveChangesAsync();

            // Map sang DTO trả về
            var selectAttendance = _mapper.Map<SelectAttendanceDTO>(attendance);
            selectAttendance.TeacherName = teacher?.TeacherFullname ?? string.Empty;
            selectAttendance.SubjectName = teacher?.Subject?.SubjectName ?? string.Empty;

            return Ok(selectAttendance);
        }

        // ====================== GET ATTENDANCE BY CLASS + DATE ======================

        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet("class/{ClassID:guid}/date/{date}")]
        [SwaggerOperation(Summary = "Get attendance for a class on a specific date", Description = "Retrieves attendance records for a specific class on a given date.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance records retrieved successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No attendance records found.")]
        public async Task<IActionResult> GetAttendanceDay(Guid ClassID, DateOnly date)
        {
            var Class = await _unit.Context.Classes.FindAsync(ClassID);

            if (Class == null)
                return BadRequest($"Class with ID {ClassID} not found.");

            var attendances = await _unit.Context.Attendances
                .Include(a => a.Teacher).ThenInclude(t => t.Subject)
                .Include(a => a.StudentsAttendance).ThenInclude(sa => sa.Student)
                .Include(a => a.TimeTable)
                .Where(a => a.DateAttendance == date &&
                            a.TimeTable != null &&
                            a.TimeTable.ClassId == ClassID)
                .ToListAsync();

            if (!attendances.Any())
                return NotFound("No attendance records found for the specified day.");

            var attendanceDTOs = _mapper.Map<List<SelectAttendanceDTO>>(attendances);
            return Ok(attendanceDTOs);
        }

        // ====================== SUMMARY FOR ALL Students ======================

        [Authorize(Roles = "Admin")]
        [HttpGet("attendance/summary")]
        [SwaggerOperation(Summary = "Get summary of student attendance", Description = "Retrieves a summary of student attendance, including partial and full absences.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance summary retrieved successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No attendance records found.")]
        public async Task<IActionResult> GetStudentsAbsenceCount()
        {
            var attendances = await _unit.Context.StudentAttendances
                .Include(s => s.Student).ThenInclude(st => st.parent)
                .Include(s => s.Student).ThenInclude(st => st.Class)
                .Include(s => s.Attendance)
                .ToListAsync();

            if (!attendances.Any())
                return NotFound("No attendance records found");

            var studentAbsentData = attendances
                .GroupBy(s => s.StudentId)
                .Select(group => new
                {
                    StudentId = group.Key,
                    StudentName = group.First().Student.StudentFullname,
                    StudentAge = group.First().Student.age,
                    StudentParent = group.First().Student.parent?.Fullname ?? "",
                    StudentClass = group.First().Student.Class?.ClassName ?? "",
                    // nghỉ 1 phần trong ngày (một số tiết vắng, một số tiết có mặt)
                    PartialAbsenceCountForDay = group
                        .GroupBy(a => a.Attendance.DateAttendance)
                        .Count(p => p.Any(a => a.Status == "absent") &&
                                    p.Count(pp => pp.Status == "present") > 0),
                    // nghỉ toàn bộ ngày
                    AbsenceCountOverall = group
                        .GroupBy(a => a.Attendance.DateAttendance)
                        .Count(dayGroup => dayGroup.All(a => a.Status == "absent"))
                })
                .ToList();

            return Ok(studentAbsentData);
        }

        // ====================== GET ATTENDANCE BY STUDENT ======================

        [Authorize(Roles = "Student,Parent")]
        [HttpGet("student/{student_id:guid}")]
        [SwaggerOperation(Summary = "Get attendance for a student", Description = "Retrieves attendance records for a specific student.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance records retrieved successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No attendance records found.")]
        public async Task<IActionResult> GetAttendanceStudent(Guid student_id)
        {
            var _student = await _unit.Context.Students.FindAsync(student_id);

            if (_student == null)
                return BadRequest($"Student with ID {student_id} not found.");

            var attendances_Student = await _unit.Context.StudentAttendances
                .Include(sa => sa.Attendance).ThenInclude(a => a.Teacher).ThenInclude(t => t.Subject)
                .Where(s => s.StudentId == student_id)
                .ToListAsync();

            if (!attendances_Student.Any())
                return NotFound($"No attendance records found for student ID {student_id}.");

            var attendances_studentDTO = _mapper.Map<List<SelectAttendaceStudentDTO>>(attendances_Student);

            return Ok(attendances_studentDTO);
        }

        // ====================== CLASS REPORT (DATE RANGE) ======================

        [Authorize(Roles = "Admin")]
        [HttpGet("report/class/{ClassID:guid}/range/{start_date}/{end_date}")]
        [SwaggerOperation(Summary = "Get attendance report for a class", Description = "Retrieves attendance report for a specific class within a date range.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance report retrieved successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No attendance records found.")]
        public async Task<IActionResult> GetAttendanceClassReport(Guid ClassID, DateOnly start_date, DateOnly end_date)
        {
            var Class = await _unit.Context.Classes.FindAsync(ClassID);

            if (Class == null)
                return BadRequest($"Class with ID {ClassID} not found.");

            var attendances = await _unit.Context.Attendances
                .Include(a => a.Teacher).ThenInclude(t => t.Subject)
                .Include(a => a.StudentsAttendance).ThenInclude(sa => sa.Student)
                .Include(a => a.TimeTable)
                .Where(a =>
                    a.DateAttendance >= start_date &&
                    a.DateAttendance <= end_date &&
                    a.TimeTable != null &&
                    a.TimeTable.ClassId == ClassID)
                .ToListAsync();

            if (!attendances.Any())
                return NotFound("No attendance records found for the specified day.");

            var attendanceDTOs = _mapper.Map<List<SelectAttendanceDTO>>(attendances);

            return Ok(attendanceDTOs);
        }

        // ====================== STUDENT REPORT (DATE RANGE) ======================

        [Authorize(Roles = "Student,Admin,Parent")]
        [HttpGet("report/student/{student_id:guid}/range/{start_date}/{end_date}")]
        [SwaggerOperation(
            Summary = "Get attendance report for a student",
            Description = "Retrieves attendance report for a specific student within a specified date range.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Attendance report retrieved successfully.")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No attendance records found.")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid student ID.")]
        public async Task<IActionResult> GetAttendanceStudentReport(Guid student_id, DateOnly start_date, DateOnly end_date)
        {
            var _student = await _unit.Context.Students.FindAsync(student_id);

            if (_student == null)
                return BadRequest($"Student with ID {student_id} not found.");

            var attendances_Student = await _unit.Context.StudentAttendances
                .Include(sa => sa.Attendance).ThenInclude(a => a.Teacher).ThenInclude(t => t.Subject)
                .Where(s =>
                    s.StudentId == student_id &&
                    s.Attendance.DateAttendance >= start_date &&
                    s.Attendance.DateAttendance <= end_date)
                .ToListAsync();

            if (!attendances_Student.Any())
                return NotFound($"No attendance records found for student ID {student_id}.");

            var attendances_studentDTO = _mapper.Map<List<SelectAttendaceStudentDTO>>(attendances_Student);

            return Ok(attendances_studentDTO);
        }
    }
}
