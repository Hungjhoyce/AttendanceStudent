using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.StudentDTO;
using AttendanceStudent.DTOs.TimeTableDTO;

namespace AttendanceStudent.DTOs.ClassDTO
{
    public class SelectClassDTO
    {
        public Guid ClassID { get; set; }         

        public string ClassName { get; set; } = string.Empty;

        public int ClassSize { get; set; }         // max no of student

        public List<SelectStudentDTO> Students { get; set; }
            = new List<SelectStudentDTO>();

        public SelectTimeTableDTO? TimeTable { get; set; }
    }
}
