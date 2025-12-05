using System;

namespace AttendanceStudent.DTOs.AttendanceDTOs
{
    public class SelectAttendaceStudentDTO
    {
        public Guid Id { get; set; }              

        public DateOnly DateAttendance { get; set; }

        public string Status { get; set; } = string.Empty;

        public string TeacherName { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;
    }
}
