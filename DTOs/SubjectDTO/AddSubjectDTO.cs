using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.SubjectDTO
{
    public class AddSubjectDTO
    {
        [Required]
        [StringLength(50)]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        public int SubjectDuration { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
