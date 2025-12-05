using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class TimeTable
    {
        [Key]
        public Guid TimeTableId { get; set; } = Guid.NewGuid();

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // one-to-one với Class (ClassID là Guid)
        public Guid? ClassId { get; set; }

        [ForeignKey(nameof(ClassId))]
        public virtual Class Class { get; set; } = default!; // navigation prop

        public virtual List<DaySchedule> DaySchedules { get; set; }
            = new List<DaySchedule>();
    }
}
