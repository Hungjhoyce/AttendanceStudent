using AttendanceStudent.Models;

namespace AttendanceStudent.Repositories
{
    public class ClassFuncRepository
    {
        AttendanceStudentContext _context;
        public ClassFuncRepository(AttendanceStudentContext context)
        {
            _context = context;
        }

        //public async Task<SelectClassDTO> SelectAbsentClass()
        //{
        //    var Students = 
        //    return await _context.Classes.Where(c => c.Students.)
        //}
    }
}
