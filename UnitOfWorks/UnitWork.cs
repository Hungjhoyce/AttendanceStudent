using AttendanceStudent.Models;
using AttendanceStudent.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace AttendanceStudent.UnitOfWorks
{
    public class UnitWork
    {
        // DbContext
        private readonly AttendanceStudentContext _context;

        // Identity (GUID key)
        private readonly UserManager<IdentityUser<Guid>> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly SignInManager<IdentityUser<Guid>> _signInManager;

        // Repositories
        private GenericRepository<Class> classRepo;
        private GenericRepository<Department> departmentRepo;
        private GenericRepository<Subject> subjectRepo;
        private GenericRepository<TimeTable> timeTableRepo;
        private GenericRepository<Attendance> attendanceRepo;
        private GenericRepository<Student> studentRepo;
        private GenericRepository<Teacher> teacherRepo;
        private GenericRepository<Parent> parentRepo;
        private GenericRepository<Admin> adminRepo;
        private NotificationFuncRepository notificationFuncRepo;
        private UserRepository userReps;
        private AttendanceFuncRepository attendanceRepository;

        public UnitWork(
            AttendanceStudentContext context,
            UserManager<IdentityUser<Guid>> userManager,
            SignInManager<IdentityUser<Guid>> signInManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // Expose DbContext (đừng tự new lại)
        public AttendanceStudentContext Context => _context;

        public GenericRepository<Admin> AdminRepo
        {
            get
            {
                if (adminRepo == null)
                    adminRepo = new GenericRepository<Admin>(_context);
                return adminRepo;
            }
        }

        public GenericRepository<Parent> ParentRepo
        {
            get
            {
                if (parentRepo == null)
                    parentRepo = new GenericRepository<Parent>(_context);
                return parentRepo;
            }
        }

        public NotificationFuncRepository NotificationFuncRepository
        {
            get
            {
                if (notificationFuncRepo == null)
                    notificationFuncRepo = new NotificationFuncRepository(_context);
                return notificationFuncRepo;
            }
        }

        public AttendanceFuncRepository AttendanceRepository
        {
            get
            {
                if (attendanceRepository == null)
                    attendanceRepository = new AttendanceFuncRepository(_context);
                return attendanceRepository;
            }
        }

        public GenericRepository<Teacher> TeacherRepo
        {
            get
            {
                if (teacherRepo == null)
                    teacherRepo = new GenericRepository<Teacher>(_context);
                return teacherRepo;
            }
        }

        public GenericRepository<Student> StudentRepo
        {
            get
            {
                if (studentRepo == null)
                    studentRepo = new GenericRepository<Student>(_context);
                return studentRepo;
            }
        }

        public GenericRepository<Attendance> AttendanceRepo
        {
            get
            {
                if (attendanceRepo == null)
                    attendanceRepo = new GenericRepository<Attendance>(_context);
                return attendanceRepo;
            }
        }

        public UserRepository UserReps
        {
            get
            {
                if (userReps == null)
                    userReps = new UserRepository(_userManager, _signInManager, _roleManager);
                return userReps;
            }
        }

        public GenericRepository<Class> ClassRepo
        {
            get
            {
                if (classRepo == null)
                    classRepo = new GenericRepository<Class>(_context);
                return classRepo;
            }
        }

        public GenericRepository<Department> DepartmentRepo
        {
            get
            {
                if (departmentRepo == null)
                    departmentRepo = new GenericRepository<Department>(_context);
                return departmentRepo;
            }
        }

        public GenericRepository<Subject> SubjectRepo
        {
            get
            {
                if (subjectRepo == null)
                    subjectRepo = new GenericRepository<Subject>(_context);
                return subjectRepo;
            }
        }

        public GenericRepository<TimeTable> TimeTableRepo
        {
            get
            {
                if (timeTableRepo == null)
                    timeTableRepo = new GenericRepository<TimeTable>(_context);
                return timeTableRepo;
            }
        }

        public async Task<int> Save()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
