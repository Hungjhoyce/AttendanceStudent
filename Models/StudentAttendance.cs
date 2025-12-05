using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class StudentAttendance
    {
        // FK tới Student (Guid)
        [ForeignKey(nameof(Student))]
        //[Required(ErrorMessage = "Student ID is required.")]
        public Guid StudentId { get; set; }

        public virtual Student Student { get; set; } = default!;

        // FK tới Attendance (Guid)
        [ForeignKey(nameof(Attendance))]
        //[Required(ErrorMessage = "Attendance ID is required.")]
        public Guid AttendanceId { get; set; }

        public virtual Attendance Attendance { get; set; } = default!;

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = default!;
    }
}
