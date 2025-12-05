using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AttendanceStudent.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceStudent.Repositories
{
    public class GenericRepository<genericEntity> where genericEntity : class
    {
        private readonly AttendanceStudentContext _context;

        public GenericRepository(AttendanceStudentContext context)
        {
            _context = context;
        }

        public async Task<List<genericEntity>> selectAll()
        {
            return await _context.Set<genericEntity>().ToListAsync();
        }

        // Id chính là Guid
        public async Task<genericEntity?> selectById(Guid id)
        {
            return await _context.Set<genericEntity>().FindAsync(id);
        }

        // Nếu vẫn muốn để một hàm riêng cho "user", cũng dùng Guid luôn
        public async Task<genericEntity?> selectUserById(Guid id)
        {
            return await _context.Set<genericEntity>().FindAsync(id);
        }

        public async Task add(genericEntity entity)
        {
            await _context.Set<genericEntity>().AddAsync(entity);
        }

        public void update(genericEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void remove(genericEntity obj)
        {
            _context.Set<genericEntity>().Remove(obj);
        }

        public virtual async Task save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
