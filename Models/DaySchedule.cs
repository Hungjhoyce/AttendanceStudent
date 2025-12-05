using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class DaySchedule
    {
        [Key]
        public Guid DayScheduleId { get; set; } = Guid.NewGuid();

        [Required]
        public string Dayname { get; set; } = default!;

        // FK tới TimeTable (dùng Guid)
        public Guid? TimeTableId { get; set; }

        [ForeignKey(nameof(TimeTableId))]
        public virtual TimeTable? TimeTable { get; set; }

        // chứa các môn học trong ngày (bảng nối với Teacher, Subject,...)
        public virtual List<SubjectDaySchedule> SubjectsScheduled { get; set; }
            = new List<SubjectDaySchedule>();
    }
}
