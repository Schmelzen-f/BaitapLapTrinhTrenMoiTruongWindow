using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public double Grade { get; set; }

        public override string ToString()
        {
            return $"{Id} - {FullName} - {Grade}";
        }
    }
}
