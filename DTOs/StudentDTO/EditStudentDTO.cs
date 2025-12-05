using System;
using System.ComponentModel.DataAnnotations;
using AttendanceStudent.Models;

namespace AttendanceStudent.DTOs.StudentDTO
{
    public class EditStudentDTO
    {
        [Required]
        public Guid Id { get; set; }                   

        public string StudentFullname { get; set; } = string.Empty;

        [Range(5, 17, ErrorMessage = "Age must be between 5 and 17 years.")]
        public int age { get; set; }

        public Status status { get; set; }

        // Class.Id = Guid
        public Guid ClassId { get; set; }

        // Parent.Id = Guid (có thể null)
        public Guid? ParentId { get; set; }

        [RegularExpression("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$",
            ErrorMessage = "Invalid Email format.")]
        public string Email { get; set; } = string.Empty;

        [RegularExpression("^[+]*[(]{0,1}[0-9]{1,4}[)]{0,1}[-\\s\\./0-9]*$",
            ErrorMessage = "Invalid phone number.")]
        public string Phonenumber { get; set; } = string.Empty;
    }
}
