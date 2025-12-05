using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttendanceStudent.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceStudent.Repositories
{
    public class AttendanceFuncRepository
    {
        private readonly AttendanceStudentContext _context;

        public AttendanceFuncRepository(AttendanceStudentContext context)
        {
            _context = context;
        }

        // Lấy danh sách điểm danh của 1 lớp trong 1 ngày
        public async Task<List<Attendance>> GetAttendancesDay(Guid classId, DateOnly date)
        {
            return await _context.Attendances
                .Include(a => a.TimeTable)
                .Where(a =>
                    a.DateAttendance == date &&
                    a.TimeTable != null &&
                    a.TimeTable.ClassId == classId)
                .ToListAsync();
        }

        // Lấy danh sách điểm danh của 1 lớp trong khoảng ngày
        public async Task<List<Attendance>> GetAttendancesClass(Guid classId, DateOnly startDate, DateOnly endDate)
        {
            return await _context.Attendances
                .Include(a => a.TimeTable)
                .Where(a =>
                    a.DateAttendance >= startDate &&
                    a.DateAttendance <= endDate &&
                    a.TimeTable != null &&
                    a.TimeTable.ClassId == classId)
                .ToListAsync();
        }

        // Tất cả bản ghi điểm danh của 1 học sinh
        public async Task<List<StudentAttendance>> GetAttendanceStudent(Guid studentId)
        {
            return await _context.StudentAttendances
                .Include(s => s.Attendance)
                .Where(s => s.StudentId == studentId)
                .ToListAsync();
        }

        // Điểm danh của 1 học sinh trong khoảng ngày
        public async Task<List<StudentAttendance>> GetAttendanceStudentRange(
            Guid studentId,
            DateOnly startDate,
            DateOnly endDate)
        {
            return await _context.StudentAttendances
                .Include(s => s.Attendance)
                .Where(s =>
                    s.StudentId == studentId &&
                    s.Attendance.DateAttendance >= startDate &&
                    s.Attendance.DateAttendance <= endDate)
                .ToListAsync();
        }
    }
}
