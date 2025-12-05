using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.DepartmentDTO
{
    public class AddDepartmentDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // danh sách Id của Teacher (Guid)
        public List<Guid>? TeachersIDs { get; set; }

        // danh sách Id của Subject (Guid)
        public List<Guid>? SubjectsIDs { get; set; }
    }
}
