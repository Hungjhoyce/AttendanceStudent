using System;
using System.ComponentModel.DataAnnotations;

namespace AttendanceStudent.DTOs.ClassDTO
{
    public class EditClassDTO : AddClassDTO
    {
        [Required]
        public Guid ClassID { get; set; }

        // false: add, true: overwrite

        public bool flagAddOrOverwrite { get; set; } = false;
    }
}
