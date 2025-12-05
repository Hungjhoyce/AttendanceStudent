using System;
using System.Collections.Generic;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class ParentProfileDto
    {
        public Guid Id { get; set; }                     

        public string Email { get; set; } = string.Empty;

        public string Fullname { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int Age { get; set; }

        public List<ParentStudentDto> Students { get; set; }
            = new List<ParentStudentDto>();
    }
}
