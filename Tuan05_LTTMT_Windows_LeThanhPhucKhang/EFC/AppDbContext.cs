using EFC;
using System.Collections.Generic;

using Microsoft.EntityFrameworkCore;

namespace EFC
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=localhost;Database=QuanLySinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
            );
        }
    }
}