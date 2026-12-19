using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySV
{
    public class Student
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public double Grade { get; set; }
        public override string ToString()
        {
            return $"{Id} - {FullName} - {Grade}";
        }

        public string diachi { get; set; } = string.Empty ;
    }
}
