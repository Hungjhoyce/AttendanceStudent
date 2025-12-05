using System;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class AttendanceRecordDto
    {
        public DateOnly Date { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
