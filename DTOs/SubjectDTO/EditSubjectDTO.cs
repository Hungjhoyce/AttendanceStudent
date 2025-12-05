using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.SubjectDTO
{
    public class EditSubjectDTO:AddSubjectDTO
    {
        [Required]
        public Guid SubjectId { get; set; }
    }
}
