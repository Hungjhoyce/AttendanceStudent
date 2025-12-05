using System;

namespace AttendanceStudent.DTOs.Account_DTOs
{
    public class AccountDTO
    {
        public Guid Id { get; set; }          

        public string Name { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Username { get; set; } = default!;
        public DateTime RegistrationDate { get; set; }
        public string Role { get; set; } = default!;
    }
}
