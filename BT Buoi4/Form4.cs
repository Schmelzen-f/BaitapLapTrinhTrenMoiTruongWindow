using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT_Buoi4
{
    public partial class Form4 : Form
    {
        public Form4(string imageFile)
        {
            InitializeComponent();

            pictureBox1.Image = Image.FromFile(imageFile);

            Text = imageFile.Substring(imageFile.LastIndexOf('\\') + 1);
        }

        public Form4()
        {
             InitializeComponent();
        }
    }
}


        
