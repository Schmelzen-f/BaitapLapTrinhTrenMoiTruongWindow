using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tuan05_Bai03_5._7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
        }
        private void lblHoTen_Click(object sender, EventArgs e)
        {
        }

        private void lblDiem_Click(object sender, EventArgs e)
        {
        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {
        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtDiem_TextChanged(object sender, EventArgs e)
        {
        }

        private void dgvSinhVien_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is Student2 sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Score.ToString();
            }
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        // ================= READ =================

        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student2> danhSach =
                        await context.Students.ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;

                    lblTrangThai.Text =
                        $"Đã tải {danhSach.Count} sinh viên.";

                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private async void btnTaiLai_Click(
            object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        // ===== CHỌN DÒNG TRÊN BẢNG =====

        private void dgvSinhVien_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is Student2 sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Score.ToString();
            }
        }

        // ================= CREATE =================

        private async void btnThem_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem)
                || !double.IsFinite(diem)
                || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                txtDiem.Focus();
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student2 sv = new Student2
                    {
                        FullName = txtHoTen.Text.Trim(),
                        Score = diem
                    };

                    context.Students.Add(sv);

                    await context.SaveChangesAsync();
                }

                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();

                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi thêm: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        // ================= UPDATE =================

        private async void btnSua_Click(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is not Student2 svDangChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diemMoi)
                || !double.IsFinite(diemMoi)
                || diemMoi < 0 || diemMoi > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student2? sv = await context.Students
                        .FindAsync(svDangChon.Id);

                    if (sv == null)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên!");
                        return;
                    }

                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Score = diemMoi;

                    await context.SaveChangesAsync();
                }

                await TaiDanhSach();

                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi sửa: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        // ================= DELETE =================

        private async void btnXoa_Click(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is not Student2 svDangChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student2? sv = await context.Students
                        .FindAsync(svDangChon.Id);

                    if (sv == null)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên!");
                        return;
                    }

                    context.Students.Remove(sv);

                    await context.SaveChangesAsync();
                }

                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();

                lblTrangThai.Text = "Đã xóa sinh viên!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi xóa: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        // ================= LỌC ĐẠT =================

        private async void btnLocDat_Click(
            object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student2> ketQua = await context.Students
                        .Where(sv => sv.Score >= 5)
                        .OrderByDescending(sv => sv.Score)
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ketQua;

                    lblTrangThai.Text =
                        $"Tìm thấy {ketQua.Count} sinh viên đạt.";

                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi lọc: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
    }
}