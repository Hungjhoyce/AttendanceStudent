using System;
using System.Collections.Generic;

namespace AttendanceStudent.DTOs.ScheduleDTOs
{
    public class DayScheduleDTO
    {
        public string Dayname { get; set; } = string.Empty;

        public List<SubjectDayScheduleDTO> SubjectDaySchedules { get; set; }
            = new List<SubjectDayScheduleDTO>();
    }
}
