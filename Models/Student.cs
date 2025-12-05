using System;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class Student : IdentityUser<Guid>
    {
        [MaxLength(100)]
        public string StudentFullname { get; set; } = default!;

        [Range(5, 17, ErrorMessage = "Age must be between 5 and 17 years.")]
        public int age { get; set; }

        public Status status { get; set; }

        // ------- Class (Guid) -------
        [ForeignKey("Class")]
        public Guid? ClassId { get; set; }          

        public virtual Class Class { get; set; }  

        // ------- Parent (Guid) -------
        [ForeignKey("parent")]
        public Guid? ParentId { get; set; }        

        public virtual Parent parent { get; set; }

        // ------- Attendances -------
        public virtual List<StudentAttendance> viewAttendances { get; set; }
            = new List<StudentAttendance>();
    }

    public enum Status
    {
        Active,
        InActive,
        Susbended,
        Fired
    }
}
