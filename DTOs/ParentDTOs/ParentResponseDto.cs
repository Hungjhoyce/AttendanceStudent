using System;
using System.Collections.Generic;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class ParentResponseDto
    {
        public Guid Id { get; set; }                

        public string Fullname { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Address { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Student.Id = Guid
        public List<Guid> StudentIds { get; set; } = new List<Guid>();

        public string UserName { get; set; } = string.Empty;
    }
}
