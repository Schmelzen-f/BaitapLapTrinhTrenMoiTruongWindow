namespace QLSinhVienn.UI
{
    partial class QLSV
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
            btnLocDat = new Button();
            btnTaiLai = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvSinhVien = new DataGridView();
            txtDiem = new TextBox();
            txtHoTen = new TextBox();
            lblTrangThai = new Label();
            lblDiem = new Label();
            lblHoTen = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // btnLocDat
            // 
            btnLocDat.BackColor = Color.MediumOrchid;
            btnLocDat.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnLocDat.Location = new Point(508, 76);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(120, 62);
            btnLocDat.TabIndex = 23;
            btnLocDat.Text = "Lọc đạt";
            btnLocDat.UseVisualStyleBackColor = false;
            btnLocDat.Click += btnLocDat_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.LightBlue;
            btnTaiLai.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnTaiLai.Location = new Point(634, 76);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(120, 62);
            btnTaiLai.TabIndex = 22;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.IndianRed;
            btnXoa.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnXoa.Location = new Point(508, 165);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 62);
            btnXoa.TabIndex = 21;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Gold;
            btnSua.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnSua.Location = new Point(635, 9);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 62);
            btnSua.TabIndex = 20;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LightGreen;
            btnThem.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            btnThem.Location = new Point(508, 8);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 62);
            btnThem.TabIndex = 19;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(45, 255);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new Size(709, 174);
            dgvSinhVien.TabIndex = 18;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // txtDiem
            // 
            txtDiem.Font = new Font("Segoe UI", 14.25F);
            txtDiem.Location = new Point(144, 120);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(344, 33);
            txtDiem.TabIndex = 17;
            txtDiem.TextChanged += txtDiem_TextChanged;
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 14.25F);
            txtHoTen.Location = new Point(144, 34);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(344, 33);
            txtHoTen.TabIndex = 16;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTrangThai.Location = new Point(45, 201);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(116, 32);
            lblTrangThai.TabIndex = 15;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.Click += lblTrangThai_Click;
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDiem.Location = new Point(45, 119);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(74, 32);
            lblDiem.TabIndex = 14;
            lblDiem.Text = "Điểm";
            lblDiem.Click += lblDiem_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHoTen.Location = new Point(45, 31);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(91, 32);
            lblHoTen.TabIndex = 13;
            lblHoTen.Text = "Họ tên";
            lblHoTen.Click += lblHoTen_Click;
            // 
            // QLSV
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
            Name = "QLSV";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnLocDat;
        private Button btnTaiLai;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvSinhVien;
        private TextBox txtDiem;
        private TextBox txtHoTen;
        private Label lblTrangThai;
        private Label lblDiem;
        private Label lblHoTen;
    }
}
