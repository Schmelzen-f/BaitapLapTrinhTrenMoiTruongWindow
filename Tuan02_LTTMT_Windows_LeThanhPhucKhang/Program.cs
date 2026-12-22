// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System;
using System.Net.Cache;

namespace Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "Khang", Age = 20 },
                new Student { Id = 2, Name = "nguỵe", Age = 17 },
                new Student { Id = 3, Name = "noc", Age = 20 },
                new Student { Id = 4, Name = "quyen", Age = 18},
                new Student { Id = 5, Name = "quang", Age = 10}
            };
            // a. In toàn bộ danh sách học sinh
            Console.WriteLine("a. DANH SACH HOC SINH:");
            Console.WriteLine(string.Join(Environment.NewLine, students));

            // b. Tìm học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. HOC SINH TU 15 -> 18 TUOI:");
            Console.WriteLine(string.Join(
                Environment.NewLine,
                students.Where(s => s.Age >= 15 && s.Age <= 18)
            ));

            // c. Tìm học sinh có tên bắt đầu bằng chữ A
            Console.WriteLine("\nc. HOC SINH BAT DAU BANG CHU A:");
            Console.WriteLine(string.Join(
                Environment.NewLine,
                students.Where(s => s.Name.StartsWith("A"))
            ));

            // d. Tính tổng tuổi
            int AgeSUM = students.Sum(s => s.Age);
            Console.WriteLine($"\nd. TONG TUOI CUA TAT CA HOC SINH: {AgeSUM}");

            // e. Tìm học sinh có tuổi lớn nhất
            int AgeMAX = students.Max(s => s.Age);
            Console.WriteLine("\ne. HOC SINH CO TUOI LON NHAT LA:");
            Console.WriteLine(string.Join(
                Environment.NewLine,
                students.Where(s => s.Age == AgeMAX)
            ));

            // f. Sắp xếp tuổi tăng dần và in danh sách
            Console.WriteLine("\nf. DANH SACH TUOI TANG DAN:");
            Console.WriteLine(string.Join(
                Environment.NewLine,
                students.OrderBy(s => s.Age)
            ));
        }
    }
}