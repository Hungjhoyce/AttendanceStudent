using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class Notification
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();   // Guid thay cho int

        [Required, StringLength(150)]
        public string Message { get; set; } = default!;

        [Required]
        public string Type { get; set; } = default!;

        public DateOnly SendDate { get; set; }

        // ----- Parent (Guid) -----
        [Required]
        public Guid ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual Parent Parent { get; set; } = default!;

        // ----- Admin (Guid) -----
        [Required]
        public Guid AdminId { get; set; }

        [ForeignKey(nameof(AdminId))]
        public virtual Admin Admin { get; set; } = default!;
    }
}
