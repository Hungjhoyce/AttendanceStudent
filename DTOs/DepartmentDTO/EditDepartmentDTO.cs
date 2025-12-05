using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.DepartmentDTO
{
    public class EditDepartmentDTO
    {
        [Required]
        public Guid Id { get; set; }                     

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // false : add , true : overwrite
        public bool flagAddOrOverwrite { get; set; } = false;

        // Teacher.Id = Guid
        public List<Guid> TeachersIDs { get; set; } = new();

        // Subject.SubjectId = Guid
        public List<Guid> SubjectsIDs { get; set; } = new();
    }
}
