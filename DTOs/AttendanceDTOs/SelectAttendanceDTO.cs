using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.StudentDTO;

namespace AttendanceStudent.DTOs.AttendanceDTOs
{
    public class SelectAttendanceDTO
    {
        public Guid Id { get; set; }                        

        public string? Feedback { get; set; }

        public DateOnly DateAttendance { get; set; }        

        public List<SelectStudentDTO> StudentsAttendance { get; set; }
            = new List<SelectStudentDTO>();

        public string TeacherName { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;
    }
}
