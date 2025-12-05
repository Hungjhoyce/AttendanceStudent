using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AttendanceStudent.Models
{
    public class Teacher : IdentityUser<Guid>
    {
        [MaxLength(100)]
        public string TeacherFullname { get; set; } = default!;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = default!;

        [Range(24, 70, ErrorMessage = "Age must be between 24 and 70 years.")]
        public int age { get; set; }

        // -------- Subject (Guid) --------
        public Guid? SubjectId { get; set; }

        [ForeignKey(nameof(SubjectId))]
        public virtual Subject Subject { get; set; } = default!;

        // -------- Department (Guid) --------
        public Guid? DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public virtual Department Department { get; set; } = default!;

        // -------- Attendances --------
        public virtual List<Attendance> AttendanceRecords { get; set; }
            = new List<Attendance>();
    }
}
