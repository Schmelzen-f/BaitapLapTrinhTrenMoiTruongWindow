using QLSinhVienn.UI;
using System;
using System.Windows.Forms;

namespace QLSinhVien.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new QLSV());
        }
    }
}