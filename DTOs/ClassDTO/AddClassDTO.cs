using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.ClassDTO
{
    public class AddClassDTO
    {
        [Required]
        public string ClassName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Class size must be at least 1")]
        public int ClassSize { get; set; } // max no of student

        // danh sách Id của Student (Guid)
        public List<Guid>? StudentsIds { get; set; }
    }
}
