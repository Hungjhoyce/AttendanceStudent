using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class Attendance
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Feedback { get; set; }

        [Column(TypeName = "date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Attendance date is required.")]
        public DateOnly DateAttendance { get; set; }

        // Quan hệ 1 - nhiều với StudentAttendance
        public virtual List<StudentAttendance> StudentsAttendance { get; set; }
            = new List<StudentAttendance>();

        // ------ Teacher (Guid) ------
        public Guid? TeacherId { get; set; }          // FK kiểu Guid

        [ForeignKey(nameof(TeacherId))]
        public virtual Teacher? Teacher { get; set; }

        // ------ TimeTable (Guid) ------
        public Guid? TimeTableId { get; set; }        // FK kiểu Guid

        [ForeignKey(nameof(TimeTableId))]
        public virtual TimeTable? TimeTable { get; set; }
    }
}
