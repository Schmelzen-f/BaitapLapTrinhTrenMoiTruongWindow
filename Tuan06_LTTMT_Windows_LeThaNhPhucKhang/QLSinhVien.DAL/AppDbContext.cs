using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace QLSinhVien.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student2> Students { get; set; } = null!;

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=QuanLySinhVien_Bai07;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
            );
        }
    }
}