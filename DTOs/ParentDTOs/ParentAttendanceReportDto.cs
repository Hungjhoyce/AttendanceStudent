using System;
using System.Collections.Generic;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class ParentAttendanceReportDto
    {
        public Guid StudentId { get; set; }                  

        public string StudentName { get; set; } = string.Empty;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public List<AttendanceRecordDto> AttendanceRecords { get; set; }
            = new List<AttendanceRecordDto>();

        public decimal AttendancePercentage { get; set; }
    }
}
