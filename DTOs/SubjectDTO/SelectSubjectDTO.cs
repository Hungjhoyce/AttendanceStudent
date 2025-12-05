using System;
using System.Collections.Generic;
using AttendanceStudent.DTOs.TeacherDTO;

namespace AttendanceStudent.DTOs.SubjectDTO
{
    public class SelectSubjectDTO
    {
        public Guid SubjectId { get; set; }         

        public string SubjectName { get; set; } = string.Empty;

        public int SubjectDuration { get; set; }

        public Guid DepartmentId { get; set; }            

        public string DeptName { get; set; } = string.Empty;

        public List<CustomSelectTeacherDTO> teachers { get; set; }
            = new List<CustomSelectTeacherDTO>();
        //public  List<SubjectDaySchedule> daysScheduled { get; set; } 
    }
}
