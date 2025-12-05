using System;
using System.ComponentModel.DataAnnotations;
using AttendanceStudent.Models;

namespace AttendanceStudent.DTOs.StudentDTO
{
    public class AddStudentDTO
    {
        [Required]
        public string StudentFullname { get; set; } = string.Empty;

        [Range(5, 17, ErrorMessage = "Age must be between 5 and 17 years.")]
        public int age { get; set; }

        public Status status { get; set; } = Status.Active; // Active, InActive, Susbended or Fired

        // Class.Id = Guid
        [Required]
        public Guid ClassId { get; set; }

        // Parent.Id = Guid (có thể null nếu chưa gán phụ huynh)
        public Guid? ParentId { get; set; }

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
