using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.TeacherDTO
{
    public class EditTeacherDTO
    {
        [Required]
        public Guid Id { get; set; }                     

        public string TeacherFullname { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int age { get; set; }

        // Subject.SubjectId = Guid
        public Guid SubjectId { get; set; }

        [RegularExpression("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$",
            ErrorMessage = "Invalid Email format.")]
        public string Email { get; set; } = string.Empty;

        [RegularExpression("^[+]*[(]{0,1}[0-9]{1,4}[)]{0,1}[-\\s\\./0-9]*$",
            ErrorMessage = "Invalid phone number.")]
        public string Phonenumber { get; set; } = string.Empty;
    }
}
