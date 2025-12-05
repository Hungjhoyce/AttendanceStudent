using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class Subject
    {
        [Key]
        public Guid SubjectId { get; set; } = Guid.NewGuid();   // Guid thay cho int SubjectId

        [Required]
        [StringLength(50)]
        public string SubjectName { get; set; } = default!;

        public int SubjectDuration { get; set; }

        // FK tới Department (Guid)
        public Guid? DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        // subject belong to one Department like math, mechanics,Calculus belongs to mathematic Department
        public virtual Department Department { get; set; } = default!;

        public virtual List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public virtual List<SubjectDaySchedule> DaysScheduled { get; set; } = new List<SubjectDaySchedule>();
    }
}
