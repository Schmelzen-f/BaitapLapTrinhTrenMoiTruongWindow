using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EFC
{
    public partial class Form1 : Form
    {
        private readonly StudentService service = new StudentService();

        public Form1()
        {
            InitializeComponent();
        }

        // Hiển thị danh sách khi mở Form
        private async void Form1_Load(object sender, EventArgs e)
        {
            await ThayDanhSach();
        }

        private async Task ThayDanhSach()
        {
            try
            {
                dgvStudents.DataSource = await service.LayDanhSachAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // THÊM
        private async void button1_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem)
                || !double.IsFinite(diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                txtDiem.Focus();
                return;
            }

            try
            {
                await service.ThemSinhVienAsync(hoTen, diem);

                MessageBox.Show("Thêm sinh viên thành công!");
                await ThayDanhSach();
                XoaNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // SỬA
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem)
                || !double.IsFinite(diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                return;
            }

            try
            {
                await service.SuaSinhVienAsync(id, hoTen, diem);

                MessageBox.Show("Đã thực hiện yêu cầu sửa.");
                await ThayDanhSach();
                XoaNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // XÓA
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            var ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                await service.XoaSinhVienAsync(id);

                MessageBox.Show("Đã thực hiện yêu cầu xóa.");
                await ThayDanhSach();
                XoaNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // HIỂN THỊ
        private async void btnHienThi_Click(object sender, EventArgs e)
        {
            await ThayDanhSach();
        }

        // LỌC SINH VIÊN ĐẠT
        private async void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                dgvStudents.DataSource =
                    await service.LocSinhVienDatAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc: " + ex.Message);
            }
        }

        // Chọn một dòng trên bảng
        private void dgvStudents_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStudents.Rows[e.RowIndex].DataBoundItem is Student sv)
            {
                txtId.Text = sv.Id.ToString();
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }
        }

        private void XoaNhapLieu()
        {
            txtId.Clear();
            txtHoTen.Clear();
            txtDiem.Clear();
            txtHoTen.Focus();
        }

        private void lblId_Click(object sender, EventArgs e) { }

        private void lblHoTen_Click(object sender, EventArgs e) { }

        private void lblDiem_Click(object sender, EventArgs e) { }

        private void txtId_TextChanged(object sender, EventArgs e) { }

        private void txtHoTen_TextChanged(object sender, EventArgs e) { }

        private void txtDiem_TextChanged(object sender, EventArgs e) { }
    }
}