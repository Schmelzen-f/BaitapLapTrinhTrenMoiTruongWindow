namespace Tuan05_Bai03_5._7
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
            lblHoTen = new Label();
            lblDiem = new Label();
            lblTrangThai = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            dgvSinhVien = new DataGridView();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLocDat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHoTen.Location = new Point(51, 39);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(91, 32);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ tên";
            lblHoTen.Click += lblHoTen_Click;
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDiem.Location = new Point(51, 127);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(74, 32);
            lblDiem.TabIndex = 1;
            lblDiem.Text = "Điểm";
            lblDiem.Click += lblDiem_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTrangThai.Location = new Point(51, 195);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(116, 32);
            lblTrangThai.TabIndex = 2;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.Click += lblTrangThai_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 14.25F);
            txtHoTen.Location = new Point(150, 42);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(344, 33);
            txtHoTen.TabIndex = 3;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // txtDiem
            // 
            txtDiem.Font = new Font("Segoe UI", 14.25F);
            txtDiem.Location = new Point(150, 128);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(344, 33);
            txtDiem.TabIndex = 4;
            txtDiem.TextChanged += txtDiem_TextChanged;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(51, 249);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new Size(709, 174);
            dgvSinhVien.TabIndex = 5;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LightGreen;
            btnThem.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnThem.Location = new Point(514, 16);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 62);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Gold;
            btnSua.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnSua.Location = new Point(641, 17);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 62);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.IndianRed;
            btnXoa.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnXoa.Location = new Point(514, 173);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 62);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.LightBlue;
            btnTaiLai.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnTaiLai.Location = new Point(640, 84);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(120, 62);
            btnTaiLai.TabIndex = 9;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnLocDat
            // 
            btnLocDat.BackColor = Color.MediumOrchid;
            btnLocDat.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnLocDat.Location = new Point(514, 84);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(120, 62);
            btnLocDat.TabIndex = 10;
            btnLocDat.Text = "Lọc đạt";
            btnLocDat.UseVisualStyleBackColor = false;
            btnLocDat.Click += btnLocDat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLocDat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtDiem);
            Controls.Add(txtHoTen);
            Controls.Add(lblTrangThai);
            Controls.Add(lblDiem);
            Controls.Add(lblHoTen);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private Label lblDiem;
        private Label lblTrangThai;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private DataGridView dgvSinhVien;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLocDat;
    }
}
