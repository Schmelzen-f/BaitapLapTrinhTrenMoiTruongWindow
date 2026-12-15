using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT_Buoi4
{
    public partial class Form6 : Form
    {
        public Form6(string msnv = "", string ten = "", string luong = "")
        {
            InitializeComponent();

            textBox1.Text = msnv;
            textBox2.Text = ten;
            textBox3.Text = luong;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        // Lấy dữ liệu từ TextBox
        public string MSNV => textBox1.Text;
        public string TenNV => textBox2.Text;
        public string Luong => textBox3.Text;

        // OK
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        // Skip
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
