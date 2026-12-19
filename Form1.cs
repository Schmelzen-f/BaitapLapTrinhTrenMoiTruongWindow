using Microsoft.EntityFrameworkCore;

namespace QuanLySV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            label5.Text = "Sẵn sàng. Hãy chạy Migration trước khi dùng.";
            await TaiDanhSach();
        }

        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> danhSach = await context.Student.ToListAsync();

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = danhSach;

                    label5.Text = $"Đã tải {danhSach.Count} sinh viên.";
                    label5.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                label5.Text = "Lỗi: " + ex.Message;
                label5.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== BUTTON 1: ADD =====
        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    context.Student.Add(new Student
                    {
                        FullName = textBox1.Text,
                        Grade = diem
                    });

                    await context.SaveChangesAsync();
                }

                label5.Text = "Đã thêm sinh viên mới!";
                label5.ForeColor = System.Drawing.Color.DarkGreen;

                textBox1.Clear();
                textBox2.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Chi tiết lỗi"
                );
            }
        }


        // ===== BUTTON 2: DELETE =====


        // ===== BUTTON 3: UPDATE =====
        private async void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = await context.Student.FindAsync(svDangChon.Id);

                    if (sv != null)
                    {
                        sv.FullName = textBox1.Text;
                        sv.Grade = diemMoi;

                        await context.SaveChangesAsync();
                    }
                }

                label5.Text = "Đã cập nhật thông tin!";
                label5.ForeColor = System.Drawing.Color.DarkGreen;

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                label5.Text = "Lỗi: " + ex.Message;
                label5.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== BUTTON 4: RELOAD =====
        private async void button4_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        // ===== BUTTON 5: LINQ =====
        private async void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> ketQua = await context.Student
                        .Where(sv => sv.Grade >= 5)
                        .OrderByDescending(sv => sv.Grade)
                        .ToListAsync();

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = ketQua;

                    label5.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                    label5.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                label5.Text = "Lỗi: " + ex.Message;
                label5.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ===== Chọn dòng -> hiển thị lên ô nhập liệu =====
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Student sv)
            {
                textBox1.Text = sv.FullName;
                textBox2.Text = sv.Grade.ToString();
            }
        }

        private async void button2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = await context.Student.FindAsync(svDangChon.Id);

                    if (sv != null)
                    {
                        context.Student.Remove(sv);
                        await context.SaveChangesAsync();
                    }
                }

                label5.Text = "Đã xóa sinh viên!";
                label5.ForeColor = System.Drawing.Color.DarkGreen;

                textBox1.Clear();
                textBox2.Clear();

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                label5.Text = "Lỗi: " + ex.Message;
                label5.ForeColor = System.Drawing.Color.Red;
            }
        }

        private async void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = await context.Student.FindAsync(svDangChon.Id);

                    if (sv != null)
                    {
                        sv.FullName = textBox1.Text;
                        sv.Grade = diemMoi;

                        await context.SaveChangesAsync();
                    }
                }

                label5.Text = "Đã cập nhật thông tin!";
                label5.ForeColor = System.Drawing.Color.DarkGreen;

                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                label5.Text = "Lỗi: " + ex.Message;
                label5.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
