using System;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class ParentStudentDto
    {
        public Guid Id { get; set; }            
        public string Fullname { get; set; } = string.Empty;

        public string Class { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
