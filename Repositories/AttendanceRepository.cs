using AttendanceStudent.Models;

namespace AttendanceStudent.Repositories
{
    public class AttendanceRepository
    {
        AttendanceStudentContext _db;
        public AttendanceRepository(AttendanceStudentContext db)
        {
            _db = db;
        }
    }
}
