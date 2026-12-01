using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id;
    public string Name;
    public int Age;
}

class Program
{
    static void Main()
    {
        List<Student> ds = new List<Student>
        {
            new Student { Id = 1, Name = "Nguyen-kun",   Age = 16 },
            new Student { Id = 2, Name = "Nguyen-san", Age = 14 },
            new Student { Id = 3, Name = "Ngo-kun",  Age = 18 },
            new Student { Id = 4, Name = "Le-kun", Age = 20 },
            new Student { Id = 5, Name = "Pham-kun",   Age = 15 },
        };

        // a. In toàn bộ danh sách
        Console.WriteLine("a. Danh sach hoc sinh:");
        foreach (var s in ds)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

        // b. Tuổi từ 15 đến 18
        Console.WriteLine("\nb. Hoc sinh tuoi tu 15 den 18:");
        var b = ds.Where(x => x.Age >= 15 && x.Age <= 18);
        foreach (var s in b)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

        // c. Tên bắt đầu bằng "A"
        Console.WriteLine("\nc. Hoc sinh ten bat dau bang A:");
        var c = ds.Where(x => x.Name.StartsWith("A"));
        foreach (var s in c)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

        // d. Tổng tuổi
        int d = ds.Sum(x => x.Age);
        Console.WriteLine($"\nd. Tong tuoi: {d}");

        // e. Học sinh tuổi lớn nhất
        var e = ds.OrderByDescending(x => x.Age).First();
        Console.WriteLine($"\ne. Hoc sinh tuoi lon nhat: {e.Name} - {e.Age}");

        // f. Sắp xếp theo tuổi tăng dần
        Console.WriteLine("\nf. Danh sach sap xep theo tuoi tang dan:");
        var f = ds.OrderBy(x => x.Age);
        foreach (var s in f)
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
    }
}