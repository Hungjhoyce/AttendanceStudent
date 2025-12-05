using System;

namespace AttendanceStudent.DTOs.AdminDTOs
{
    public class EditAdminDTO
    {
        public Guid Id { get; set; }                 
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
