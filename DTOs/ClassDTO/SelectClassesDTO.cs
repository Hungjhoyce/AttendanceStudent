using System;

namespace AttendanceStudent.DTOs.ClassDTO
{
    public class SelectClassesDTO
    {
        public Guid ClassID { get; set; }      

        public string ClassName { get; set; } = string.Empty;

        public int ClassSize { get; set; }
    }
}
