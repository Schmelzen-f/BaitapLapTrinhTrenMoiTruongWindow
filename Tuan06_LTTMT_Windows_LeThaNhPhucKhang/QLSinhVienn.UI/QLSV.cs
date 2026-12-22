using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLSinhVien.BLL;
using QLSinhVien.DAL;

namespace QLSinhVienn.UI
{
    public partial class QLSV : Form
    {
        private readonly StudentBLL bll = new StudentBLL();

        public QLSV()
        {
            InitializeComponent();

            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.AllowUserToAddRows = false;

            dgvSinhVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSinhVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += QLSV_Load;
        }

        // ================= LOAD FORM =================

        private async void QLSV_Load(object? sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        // ================= HIỂN THỊ =================

        private async Task TaiDanhSach()
        {
            try
            {
                var danhSach = await bll.GetAllAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSach;

                lblTrangThai.Text =
                    $"Đã tải {danhSach.Count} sinh viên.";

                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi tải dữ liệu";
                lblTrangThai.ForeColor = Color.Red;
                MessageBox.Show(ex.Message);
            }
        }

        // ================= THÊM =================

        private async void btnThem_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                txtDiem.Focus();
                return;
            }

            try
            {
                Student2 sv = new Student2
                {
                    FullName = txtHoTen.Text.Trim(),
                    Score = diem
                };

                await bll.AddAsync(sv);

                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();
                txtHoTen.Focus();

                lblTrangThai.Text = "Thêm thành công!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= SỬA =================

        private async void btnSua_Click(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is not Student2 svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                Student2 sv = new Student2
                {
                    Id = svChon.Id,
                    FullName = txtHoTen.Text.Trim(),
                    Score = diem
                };

                bool ketQua = await bll.UpdateAsync(sv);

                if (!ketQua)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                await TaiDanhSach();

                lblTrangThai.Text = "Sửa thành công!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= XÓA =================

        private async void btnXoa_Click(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is not Student2 sv)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có muốn xóa {sv.FullName}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                bool ketQua = await bll.DeleteAsync(sv.Id);

                if (!ketQua)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                await TaiDanhSach();

                txtHoTen.Clear();
                txtDiem.Clear();

                lblTrangThai.Text = "Xóa thành công!";
                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= LỌC ĐẠT =================

        private async void btnLocDat_Click(
            object sender, EventArgs e)
        {
            try
            {
                var danhSach = await bll.GetDatAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSach;

                lblTrangThai.Text =
                    $"Có {danhSach.Count} sinh viên đạt.";

                lblTrangThai.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= TẢI LẠI =================

        private async void btnTaiLai_Click(
            object sender, EventArgs e)
        {
            await TaiDanhSach();

            txtHoTen.Clear();
            txtDiem.Clear();
        }

        // ================= CHỌN DÒNG =================

        private void dgvSinhVien_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem
                is Student2 sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Score.ToString();
            }
        }

        // ================= SỰ KIỆN CŨ =================

        private void lblHoTen_Click(
            object sender, EventArgs e)
        {
        }

        private void txtHoTen_TextChanged(
            object sender, EventArgs e)
        {
        }

        private void lblDiem_Click(
            object sender, EventArgs e)
        {
        }

        private void txtDiem_TextChanged(
            object sender, EventArgs e)
        {
        }

        private void lblTrangThai_Click(
            object sender, EventArgs e)
        {
        }
    }
}