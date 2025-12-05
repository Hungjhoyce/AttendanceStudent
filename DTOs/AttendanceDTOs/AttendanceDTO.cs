using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.AttendanceDTOs
{
    public class AttendanceDTO
    {
        [Required]
        public DateOnly DateAttendance { get; set; }

        public string? Feedback { get; set; }

        [Required]
        public List<StudentAttendanceDTO> Students { get; set; } = new();

        [Required]
        public Guid TeacherId { get; set; }   
    }
}
