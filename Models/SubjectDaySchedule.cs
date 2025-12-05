using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class SubjectDaySchedule
    {
        // FK tới Subject (Guid)
        public Guid SubjectId { get; set; }
        public virtual Subject Subject { get; set; } = default!;

        // FK tới DaySchedule (Guid)
        public Guid DayScheduleId { get; set; }
        public virtual DaySchedule DaySchedule { get; set; } = default!;

        [Column(TypeName = "time")]
        public TimeSpan StartTime { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan EndTime { get; set; }
    }
}
