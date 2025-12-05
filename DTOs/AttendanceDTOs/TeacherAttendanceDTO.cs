using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.AttendanceDTOs
{
    public class TeacherAttendanceDTO
    {
        [Required]
        public Guid TeacherId { get; set; }
    }
}
