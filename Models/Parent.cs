using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.Models
{
    public class Parent : IdentityUser<Guid>
    {
        [Required, StringLength(50)]
        public string Fullname { get; set; } = default!;

        public int age { get; set; }

        [Required, StringLength(200)]
        public string Address { get; set; } = default!;

        public virtual List<Student> Students { get; set; } = new List<Student>();
    }
}
