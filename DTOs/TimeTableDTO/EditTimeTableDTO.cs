using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.TimeTableDTO
{
    public class EditTimeTableDTO : AddTimeTableDTO
    {
        [Required]
        public Guid TimeTableId { get; set; }  
    }
}
