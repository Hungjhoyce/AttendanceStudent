using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.Models
{
    public class Department
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();   // dùng Guid thay int

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        public virtual List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public virtual List<Subject> Subjects { get; set; } = new List<Subject>(); // one dept have several subjects
    }
}
