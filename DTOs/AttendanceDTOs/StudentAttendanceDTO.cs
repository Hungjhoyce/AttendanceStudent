using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.AttendanceDTOs
{
    public class StudentAttendanceDTO
    {
        [Required]
        public Guid StudentId { get; set; }      

        [Required]
        public string Status { get; set; } = string.Empty;  
    }
}
