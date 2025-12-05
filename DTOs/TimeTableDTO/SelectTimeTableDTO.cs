using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.ScheduleDTOs;

namespace AttendanceStudent.DTOs.TimeTableDTO
{
    public class SelectTimeTableDTO
    {
        public Guid TimeTableId { get; set; }          // trước là int

        public DateTime CreatedDate { get; set; }

        public List<DayScheduleDTO> daySchedules { get; set; }
            = new List<DayScheduleDTO>();
    }
}
