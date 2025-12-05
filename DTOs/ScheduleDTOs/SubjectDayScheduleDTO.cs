using System;

namespace AttendanceStudent.DTOs.ScheduleDTOs
{
    public class SubjectDayScheduleDTO
    {
        public string SubjectName { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}
