using System;
using AutoMapper.Configuration.Annotations;

namespace AttendanceStudent.DTOs.StudentDTO
{
    public class SelectStudentDTO
    {
        [Ignore]
        public Guid id { get; set; }         

        public string username { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public int age { get; set; }
        public string ParentName { get; set; } = string.Empty;
    }
}
