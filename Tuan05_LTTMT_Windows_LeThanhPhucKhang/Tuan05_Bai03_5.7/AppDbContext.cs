using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Tuan05_Bai03_5._7
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student2> Students { get; set; } = null!;

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=QuanLySinhVien_Bai03;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
            );
        }
    }
}