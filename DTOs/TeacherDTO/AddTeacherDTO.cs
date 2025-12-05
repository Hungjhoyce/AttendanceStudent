using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.TeacherDTO
{
    public class AddTeacherDTO
    {
        [Required]
        public string TeacherFullname { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int age { get; set; }

        [Required]
        public Guid SubjectId { get; set; }

        [Required]
        public string username { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters, contain upper, lower case and a digit.")]
        public string password { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$",
            ErrorMessage = "Invalid Email format.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^[+]*[(]{0,1}[0-9]{1,4}[)]{0,1}[-\\s\\./0-9]*$",
            ErrorMessage = "Invalid phone number.")]
        public string Phonenumber { get; set; } = string.Empty;
    }
}
