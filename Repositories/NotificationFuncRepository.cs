using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttendanceStudent.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceStudent.Repositories
{
    public class NotificationFuncRepository
    {
        private readonly AttendanceStudentContext _context;

        public NotificationFuncRepository(AttendanceStudentContext context)
        {
            _context = context;
        }

        public async Task AddNotifications(List<Notification> notifications)
        {
            await _context.Notifications.AddRangeAsync(notifications);
            // Lưu ý: SaveChanges() nên được gọi ở UnitOfWork hoặc service bên ngoài
        }

        public async Task<List<Notification>> GetNotificationOfParent(Guid parentId)
        {
            return await _context.Notifications
                .Where(n => n.ParentId == parentId)
                .ToListAsync();
        }

        public async Task<List<Student>> GetStudentsFromParent(Guid parentId)
        {
            return await _context.Students
                .Where(s => s.ParentId == parentId)
                .ToListAsync();
        }
    }
}
