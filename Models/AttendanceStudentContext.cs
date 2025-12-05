using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AttendanceStudent.Models
{
    // Dùng Identity với khóa chính là Guid
    public class AttendanceStudentContext
        : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
    {
        public AttendanceStudentContext(DbContextOptions<AttendanceStudentContext> options)
            : base(options)
        {
        }

        // Nếu không dùng parameterless ctor ở đâu thì có thể bỏ, 
        // nhưng tạm để lại cho design-time nếu bạn cần
        public AttendanceStudentContext()
        {
        }

        public virtual DbSet<Student> Students { get; set; } = default!;
        public virtual DbSet<Class> Classes { get; set; } = default!;
        public virtual DbSet<Department> Departments { get; set; } = default!;
        public virtual DbSet<Subject> Subjects { get; set; } = default!;
        public virtual DbSet<Teacher> Teachers { get; set; } = default!;
        public virtual DbSet<TimeTable> TimeTables { get; set; } = default!;
        public virtual DbSet<Admin> Admins { get; set; } = default!;
        public virtual DbSet<Attendance> Attendances { get; set; } = default!;
        public virtual DbSet<DaySchedule> DaySchedules { get; set; } = default!;
        public virtual DbSet<Parent> Parents { get; set; } = default!;
        public virtual DbSet<StudentAttendance> StudentAttendances { get; set; } = default!;
        public virtual DbSet<Notification> Notifications { get; set; } = default!;
        public virtual DbSet<SubjectDaySchedule> SubjectDaySchedules { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite key cho StudentAttendance (Guid StudentId + Guid AttendanceId)
            modelBuilder.Entity<StudentAttendance>()
                .HasKey(s => new { s.StudentId, s.AttendanceId });

            // Composite key cho SubjectDaySchedule (Guid SubjectId + Guid DayScheduleId)
            modelBuilder.Entity<SubjectDaySchedule>()
                .HasKey(d => new { d.SubjectId, d.DayScheduleId });

            // (Tuỳ chọn) Nếu muốn rõ ràng về quan hệ:
            // modelBuilder.Entity<StudentAttendance>()
            //     .HasOne(sa => sa.Student)
            //     .WithMany(s => s.viewAttendances)
            //     .HasForeignKey(sa => sa.StudentId);

            // modelBuilder.Entity<StudentAttendance>()
            //     .HasOne(sa => sa.Attendance)
            //     .WithMany(a => a.StudentsAttendance)
            //     .HasForeignKey(sa => sa.AttendanceId);

            // modelBuilder.Entity<SubjectDaySchedule>()
            //     .HasOne(sd => sd.Subject)
            //     .WithMany(s => s.DaysScheduled)
            //     .HasForeignKey(sd => sd.SubjectId);

            // modelBuilder.Entity<SubjectDaySchedule>()
            //     .HasOne(sd => sd.DaySchedule)
            //     .WithMany(d => d.SubjectsScheduled)
            //     .HasForeignKey(sd => sd.DayScheduleId);

            // Set DeleteBehavior = SetNull cho tất cả FK
            foreach (var fk in modelBuilder.Model
             .GetEntityTypes()
             .SelectMany(e => e.GetForeignKeys()))
            {
                var tableName = fk.DeclaringEntityType.GetTableName();
                if (tableName != null && tableName.StartsWith("AspNet"))
                    continue;

                fk.DeleteBehavior = DeleteBehavior.Restrict; // hoặc ClientSetNull, tuỳ bạn
            }


            // Nếu sau này bạn dùng IdentityUserRole<Guid>:
            // modelBuilder.Entity<IdentityUserRole<Guid>>()
            //     .HasOne<IdentityUser<Guid>>()
            //     .WithMany()
            //     .HasForeignKey(ur => ur.UserId)
            //     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
