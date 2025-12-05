using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceStudent.Models
{
    public class Class
    {
        [Key]
        public Guid ClassID { get; set; } = Guid.NewGuid(); // dùng Guid thay cho int

        [Required]
        [MaxLength(50)]
        public string ClassName { get; set; } = default!;

        public int ClassSize { get; set; } // max no of student

        // chứa danh sách môn + giáo viên, nên thường sẽ là 1-nhiều
        public virtual TimeTable? TimeTable { get; set; }

        public virtual List<Student> Students { get; set; } = new List<Student>();
    }
}
