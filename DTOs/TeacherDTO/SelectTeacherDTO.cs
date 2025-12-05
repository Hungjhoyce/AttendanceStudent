using System;

namespace AttendanceStudent.DTOs.TeacherDTO
{
    public class SelectTeacherDTO : EditTeacherDTO
    {
      
        public Guid DepartmentId { get; set; }        

        //public string Department_name { get; set; }
        public string username { get; set; } = string.Empty;
    }
}
