using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tuan05_Bai01
{
    public partial class Form1 : Form
    {
        private int soLanClick = 0;
        private bool dangTai = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Sẵn sàng. Hãy bấm 1 trong 2 nút bên dưới.";
            lblSoLan.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
        }

        // CÁCH 1: ĐỒNG BỘ
        private void btnDongBo_Click(object sender, EventArgs e)
        {
            soLanClick = 0;
            dangTai = true;

            lblSoLan.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
            lblTrangThai.Text = "Đang tải (đồng bộ)...";
            lblTrangThai.Refresh();

            // Khóa UI Thread trong 3 giây
            Thread.Sleep(3000);

            lblTrangThai.Text = "Đã tải xong (đồng bộ)!";
            dangTai = false;
        }

        // CÁCH 2: BẤT ĐỒNG BỘ
        private async void btnBatDongBo_Click(object sender, EventArgs e)
        {
            if (dangTai) return;

            soLanClick = 0;
            dangTai = true;

            lblSoLan.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
            lblTrangThai.Text = "Đang tải (bất đồng bộ)...";

            btnDongBo.Enabled = false;
            btnBatDongBo.Enabled = false;

            // Chờ 3 giây mà không khóa UI Thread
            await Task.Delay(3000);

            lblTrangThai.Text = "Đã tải xong (bất đồng bộ)!";
            dangTai = false;

            btnDongBo.Enabled = true;
            btnBatDongBo.Enabled = true;
        }

        // Nút kiểm tra Form có phản hồi hay không
        private void btnClickThu_Click(object sender, EventArgs e)
        {
            if (dangTai)
            {
                soLanClick++;
                lblSoLan.Text =
                    $"Số lần bấm nút 'Click thử' trong lúc chờ: {soLanClick}";
            }
        }

        private void lblSoLan_Click(object sender, EventArgs e)
        {
        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {
        }

        private void lblHuongDan_Click(object sender, EventArgs e)
        {
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }
    }
}