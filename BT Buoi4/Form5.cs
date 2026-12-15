using System;
using System.Windows.Forms;

namespace BT_Buoi4
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.AllowUserToAddRows = false;
        }

        // THÊM
        private void button1_Click(object sender, EventArgs e)
        {
            Form6 f = new Form6();

            if (f.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(f.MSNV, f.TenNV, f.Luong);
            }
        }

        // SỬA
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn nhân viên cần sửa!");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            Form6 f = new Form6(
                row.Cells[0].Value.ToString(),
                row.Cells[1].Value.ToString(),
                row.Cells[2].Value.ToString()
            );

            if (f.ShowDialog() == DialogResult.OK)
            {
                row.Cells[0].Value = f.MSNV;
                row.Cells[1].Value = f.TenNV;
                row.Cells[2].Value = f.Luong;
            }
        }

        // XÓA
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(
                    dataGridView1.SelectedRows[0].Index
                );
            }
            else
            {
                MessageBox.Show("Chọn nhân viên cần xóa!");
            }
        }

        // ĐÓNG
        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}