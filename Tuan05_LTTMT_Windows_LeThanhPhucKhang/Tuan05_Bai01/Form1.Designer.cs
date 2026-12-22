namespace Tuan05_Bai01
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblHuongDan = new Label();
            btnClickThu = new Button();
            btnDongBo = new Button();
            btnBatDongBo = new Button();
            lblTrangThai = new Label();
            lblSoLan = new Label();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(95, 31);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(555, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "DEMO: ĐỒNG BỘ vs BẤT ĐỒNG BỘ";
            lblTieuDe.TextAlign = ContentAlignment.TopCenter;
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // lblHuongDan
            // 
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHuongDan.Location = new Point(25, 102);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(692, 50);
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = "Bấm 1 trong 2 nút bên dưới (mỗi nút chờ 3 giây), rồi NGAY LẬP TỨC thử bấm nút \r\n'Click thử' nhiều lần để xem Form có phản hồi không.";
            lblHuongDan.TextAlign = ContentAlignment.TopCenter;
            lblHuongDan.Click += lblHuongDan_Click;
            // 
            // btnClickThu
            // 
            btnClickThu.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClickThu.Location = new Point(217, 307);
            btnClickThu.Name = "btnClickThu";
            btnClickThu.Size = new Size(231, 58);
            btnClickThu.TabIndex = 2;
            btnClickThu.Text = "Click thử (xem Form)";
            btnClickThu.UseVisualStyleBackColor = true;
            btnClickThu.Click += btnClickThu_Click;
            // 
            // btnDongBo
            // 
            btnDongBo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnDongBo.Location = new Point(52, 176);
            btnDongBo.Name = "btnDongBo";
            btnDongBo.Size = new Size(243, 51);
            btnDongBo.TabIndex = 3;
            btnDongBo.Text = "Tải dữ liệu (Đồng bộ)";
            btnDongBo.UseVisualStyleBackColor = true;
            btnDongBo.Click += btnDongBo_Click;
            // 
            // btnBatDongBo
            // 
            btnBatDongBo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnBatDongBo.Location = new Point(434, 176);
            btnBatDongBo.Name = "btnBatDongBo";
            btnBatDongBo.Size = new Size(267, 51);
            btnBatDongBo.TabIndex = 4;
            btnBatDongBo.Text = "Tải dữ liệu (Bất đồng bộ)";
            btnBatDongBo.UseVisualStyleBackColor = true;
            btnBatDongBo.Click += btnBatDongBo_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.Navy;
            lblTrangThai.Location = new Point(148, 254);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(438, 30);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Sẵn sàng. Hãy bấm 1 trong 2 nút bên dưới.";
            lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
            lblTrangThai.Click += lblTrangThai_Click;
            // 
            // lblSoLan
            // 
            lblSoLan.AutoSize = true;
            lblSoLan.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoLan.ForeColor = Color.Green;
            lblSoLan.Location = new Point(164, 368);
            lblSoLan.Name = "lblSoLan";
            lblSoLan.Size = new Size(402, 30);
            lblSoLan.TabIndex = 6;
            lblSoLan.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
            lblSoLan.TextAlign = ContentAlignment.MiddleCenter;
            lblSoLan.Click += lblSoLan_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSoLan);
            Controls.Add(lblTrangThai);
            Controls.Add(btnBatDongBo);
            Controls.Add(btnDongBo);
            Controls.Add(btnClickThu);
            Controls.Add(lblHuongDan);
            Controls.Add(lblTieuDe);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblHuongDan;
        private Button btnClickThu;
        private Button btnDongBo;
        private Button btnBatDongBo;
        private Label lblTrangThai;
        private Label lblSoLan;
    }
}
