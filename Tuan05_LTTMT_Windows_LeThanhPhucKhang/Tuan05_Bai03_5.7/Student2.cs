using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tuan05_Bai03_5._7
{
    public class Student2
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public double Score { get; set; }

        public override string ToString()
        {
            return $"{Id} - {FullName} - {Score}";
        }
    }
}