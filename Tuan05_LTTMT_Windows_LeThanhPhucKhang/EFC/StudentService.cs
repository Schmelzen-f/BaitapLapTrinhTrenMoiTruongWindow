using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EFC
{
    public class StudentService
    {
        // CREATE - Thêm sinh viên
        public async Task ThemSinhVienAsync(string hoTen, double diem)
        {
            using (var context = new AppDbContext())
            {
                Student svMoi = new Student
                {
                    FullName = hoTen,
                    Grade = diem
                };

                context.Students.Add(svMoi);

                await context.SaveChangesAsync();
            }
        }

        // READ - Lấy danh sách sinh viên
        public async Task<List<Student>> LayDanhSachAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Students.ToListAsync();
            }
        }

        // Lọc sinh viên đạt điểm từ 5 trở lên
        public async Task<List<Student>> LocSinhVienDatAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Students
                    .Where(sv => sv.Grade >= 5)
                    .OrderByDescending(sv => sv.Grade)
                    .ToListAsync();
            }
        }

        // UPDATE - Sửa sinh viên
        public async Task SuaSinhVienAsync(
            int id, string hoTenMoi, double diemMoi)
        {
            using (var context = new AppDbContext())
            {
                Student? sv = await context.Students.FindAsync(id);

                if (sv != null)
                {
                    sv.FullName = hoTenMoi;
                    sv.Grade = diemMoi;

                    await context.SaveChangesAsync();
                }
            }
        }

        // DELETE - Xóa sinh viên
        public async Task XoaSinhVienAsync(int id)
        {
            using (var context = new AppDbContext())
            {
                Student? sv = await context.Students.FindAsync(id);

                if (sv != null)
                {
                    context.Students.Remove(sv);

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}