using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.SubjectDTO;
using AttendanceStudent.DTOs.TeacherDTO;

namespace AttendanceStudent.DTOs.DepartmentDTO
{
    public class SelectDepartmentDTO
    {
        public Guid Id { get; set; }  

        public string Name { get; set; } = string.Empty;

        public List<CustomSelectTeacherDTO> Teachers { get; set; }
            = new List<CustomSelectTeacherDTO>();

        public List<CustomSelectSubjectDTO> Subjects { get; set; }
            = new List<CustomSelectSubjectDTO>();
    }
}
