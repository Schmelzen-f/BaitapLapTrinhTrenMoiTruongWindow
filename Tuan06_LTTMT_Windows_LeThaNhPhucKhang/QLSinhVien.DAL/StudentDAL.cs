using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace QLSinhVien.DAL
{
    public class StudentDAL
    {
        public async Task<List<Student2>> GetAllAsync()
        {
            using var db = new AppDbContext();

            return await db.Students
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task AddAsync(Student2 sv)
        {
            using var db = new AppDbContext();

            db.Students.Add(sv);

            await db.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Student2 sv)
        {
            using var db = new AppDbContext();

            var student = await db.Students.FindAsync(sv.Id);

            if (student == null)
                return false;

            student.FullName = sv.FullName;
            student.Score = sv.Score;

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var db = new AppDbContext();

            var student = await db.Students.FindAsync(id);

            if (student == null)
                return false;

            db.Students.Remove(student);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<List<Student2>> GetDatAsync()
        {
            using var db = new AppDbContext();

            return await db.Students
                .AsNoTracking()
                .Where(s => s.Score >= 5)
                .OrderByDescending(s => s.Score)
                .ToListAsync();
        }
    }
}
