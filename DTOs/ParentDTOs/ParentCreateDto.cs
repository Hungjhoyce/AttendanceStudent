using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.ParentDTOs
{
    public class ParentCreateDto
    {
        [Required, StringLength(50)]
        public string Fullname { get; set; } = string.Empty;

        [Required, Range(22, 100)]
        public int Age { get; set; }

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty; // Role added for role-based registration

        [Required]
        public string Username { get; set; } = string.Empty; // Username added for user creation
    }
}
