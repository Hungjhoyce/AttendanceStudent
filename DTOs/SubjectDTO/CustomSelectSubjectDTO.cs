using System;

namespace AttendanceStudent.DTOs.SubjectDTO
{
    public class CustomSelectSubjectDTO
    {
        public Guid SubjectId { get; set; }     

        public string SubjectName { get; set; } = string.Empty;
    }
}
