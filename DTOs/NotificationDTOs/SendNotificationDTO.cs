using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AttendanceStudent.DTOs.StudentDTO;

namespace AttendanceStudent.DTOs.NotificationDTOs
{
    public class SendNotificationDTO
    {
        [Required, StringLength(150)]
        public string Message { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        public DateOnly SendDate { get; set; }  

        public List<SelectStudentDTO> Students { get; set; }
            = new List<SelectStudentDTO>();

        [Required]
        public Guid AdminId { get; set; }       
    }
}
