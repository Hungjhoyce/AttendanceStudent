using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.ParentDTOs;
using AttendanceStudent.DTOs.StudentDTO;

namespace AttendanceStudent.DTOs.NotificationDTOs
{
    public class SelectNotificationDTO
    {
        public Guid Id { get; set; }                     

        public string Message { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public DateOnly SendDate { get; set; }           

        public SelectParentDTO Parent { get; set; } = default!;

        public string AdminName { get; set; } = string.Empty;   

        public List<SudentNotificationDTO> Students { get; set; }
            = new List<SudentNotificationDTO>();
    }
}
