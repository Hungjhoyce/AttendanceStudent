using System;

namespace AttendanceStudent.DTOs.TeacherDTO
{
    public class CustomSelectTeacherDTO
    {
        public Guid Id { get; set; }                

        public string TeacherFullname { get; set; } = string.Empty;
    }
}
