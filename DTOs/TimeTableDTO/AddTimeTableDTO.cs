using System;

namespace AttendanceStudent.DTOs.TimeTableDTO
{
    public class AddTimeTableDTO
    {
        //public Guid TimeTableId { get; set; }
        //public DateTime CreatedDate { get; set; }

        // Class.ClassID = Guid
        public Guid ClassID { get; set; }          // trước là int

        public string? ClassName { get; set; }     // chỉ để hiển thị, không bắt buộc

        //public virtual List<DaySchedule> DaySchedules { get; set; } = new List<DaySchedule>();
    }
}
