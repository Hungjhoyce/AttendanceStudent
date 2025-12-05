using AttendanceStudent.DTOs.ParentDTOs;
using AttendanceStudent.Models;
using AttendanceStudent.UnitOfWorks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "Admin")]
    public class ParentController : ControllerBase
    {
        private readonly UnitWork _unit;
        private readonly IMapper _mapper;

        public ParentController(UnitWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // ====================== GET ALL PARENTS ======================

        [HttpGet]
        [SwaggerOperation(
            Summary = "Retrieves all Parents",
            Description = "Fetches a list of all Parents in the school"
        )]
        [SwaggerResponse(200, "Successfully retrieved the list of Parents", typeof(List<ParentResponseDto>))]
        [SwaggerResponse(404, "No parents found")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAllParents()
        {
            // Lấy thẳng từ DbContext thay vì UserReps (UserReps trả IdentityUser<Guid>)
            var parents = await _unit.Context.Parents
                .Include(p => p.Students)
                .ToListAsync();

            if (!parents.Any())
                return NotFound("There are no Parents");

            var parentDTOs = _mapper.Map<List<ParentResponseDto>>(parents);
            return Ok(parentDTOs);
        }

        // ====================== GET PARENT BY ID ======================

        // Lưu ý: class này [Authorize(Roles="Admin")] ở trên,
        // thêm [Authorize(Roles="Parent")] ở đây nghĩa là phải có CẢ Admin lẫn Parent.
        // Nếu bạn muốn Parent tự xem chính mình thì cần chỉnh policy, nhưng mình giữ nguyên như code gốc.
        [Authorize(Roles = "Parent")]
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Retrieves a Parent by ID", Description = "Fetches a single Parent details based on its unique ID.")]
        [SwaggerResponse(200, "Successfully retrieved the Parent", typeof(ParentResponseDto))]
        [SwaggerResponse(404, "Parent not found")]
        public async Task<IActionResult> GetParentById(Guid id)
        {
            var parent = await _unit.Context.Parents
                .Include(p => p.Students)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parent == null)
                return NotFound($"No Parent found with the id: {id}.");

            var parentDTO = _mapper.Map<ParentResponseDto>(parent);
            return Ok(parentDTO);
        }

        // ====================== CREATE PARENT ======================

        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new Parent", Description = "Adds a new Parent info to the system.")]
        [SwaggerResponse(201, "The Parent was created", typeof(ParentResponseDto))]
        [SwaggerResponse(400, "The Parent data is invalid")]
        public async Task<IActionResult> CreateParent([FromBody] ParentCreateDto parentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Map DTO -> Parent (kế thừa IdentityUser<Guid>)
            var newParent = _mapper.Map<Parent>(parentDTO);

            // Đảm bảo các trường Identity cơ bản được set:
            newParent.UserName = parentDTO.Username;
            newParent.Email = parentDTO.Email;

            var createResult = await _unit.UserReps.CreateUser(newParent, parentDTO.Password);

            if (!createResult.Succeeded)
                return BadRequest(createResult.Errors);

            // Nếu bạn muốn gán role "Parent" luôn:
            // await _unit.UserReps.AddRole(newParent, parentDTO.Role ?? "Parent");

            var createdParent = _mapper.Map<ParentResponseDto>(newParent);
            return CreatedAtAction(nameof(GetParentById), new { id = newParent.Id }, createdParent);
        }

        // ====================== UPDATE PARENT ======================

        [HttpPut("{id:guid}")]
        [SwaggerOperation(Summary = "Updates an existing Parent", Description = "Edits a Parent's information by ID.")]
        [SwaggerResponse(200, "The Parent was updated successfully", typeof(ParentResponseDto))]
        [SwaggerResponse(404, "Parent not found")]
        public async Task<IActionResult> UpdateParent(Guid id, [FromBody] ParentUpdateDto parentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var parent = await _unit.Context.Parents
                .Include(p => p.Students)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parent == null)
                return NotFound($"No Parent found with the id: {id}.");

            _mapper.Map(parentDTO, parent);

            // Nếu DTO cho phép update Email/UserName thì có thể set thêm:
            if (!string.IsNullOrEmpty(parentDTO.Email))
                parent.Email = parentDTO.Email;

            var updateResult = await _unit.UserReps.UpdateUser(parent);

            if (!updateResult.Succeeded)
                return BadRequest(updateResult.Errors);

            return Ok(_mapper.Map<ParentResponseDto>(parent));
        }

        // ====================== DELETE PARENT ======================

        [HttpDelete("{id:guid}")]
        [SwaggerOperation(Summary = "Deletes a Parent", Description = "Removes a Parent from the system.")]
        [SwaggerResponse(200, "Parent deleted successfully")]
        [SwaggerResponse(404, "Parent not found")]
        public async Task<IActionResult> DeleteParent(Guid id)
        {
            var parent = await _unit.Context.Parents.FindAsync(id);
            if (parent == null)
                return NotFound($"No Parent found with the id: {id}.");

            var deleteResult = await _unit.UserReps.RemoveUser(parent);

            if (!deleteResult.Succeeded)
                return BadRequest(deleteResult.Errors);

            return Ok("Parent deleted successfully.");
        }

        // ====================== VIEW ATTENDANCE REPORT ======================

        [HttpGet("attendance/{studentId:guid}")]
        [SwaggerOperation(
            Summary = "View Attendance Report",
            Description = "Fetches the attendance report of a specific student."
        )]
        [SwaggerResponse(200, "Attendance report retrieved successfully", typeof(ParentAttendanceReportDto))]
        [SwaggerResponse(404, "Student not found")]
        public async Task<ActionResult<ParentAttendanceReportDto>> ViewAttendanceReport(
            Guid studentId,
            [FromQuery] DateOnly startDate,
            [FromQuery] DateOnly endDate)
        {
            var student = await _unit.StudentRepo.selectUserById(studentId);

            if (student == null)
                return NotFound($"No Student found with the id: {studentId}.");

            var attendanceRecords = student.viewAttendances
                .Where(va => va.Attendance.DateAttendance >= startDate &&
                             va.Attendance.DateAttendance <= endDate)
                .Select(va => new AttendanceRecordDto
                {
                    Date = va.Attendance.DateAttendance,
                    Status = va.Status
                }).ToList();

            var totalDays = (endDate.DayNumber - startDate.DayNumber) + 1;
            var presentDays = attendanceRecords.Count(r => r.Status == "Present");
            var attendancePercentage = totalDays > 0
                ? (decimal)presentDays / totalDays * 100
                : 0;

            return new ParentAttendanceReportDto
            {
                StudentId = student.Id,
                StudentName = student.StudentFullname,
                StartDate = startDate,
                EndDate = endDate,
                AttendanceRecords = attendanceRecords,
                AttendancePercentage = attendancePercentage
            };
        }
    }
}
