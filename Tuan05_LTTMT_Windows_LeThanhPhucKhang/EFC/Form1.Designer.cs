namespace EFC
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
            lblId = new Label();
            lblHoTen = new Label();
            lblDiem = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnHienThi = new Button();
            btnLoc = new Button();
            dgvStudents = new DataGridView();
            txtId = new TextBox();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblId.Location = new Point(40, 47);
            lblId.Name = "lblId";
            lblId.Size = new Size(138, 30);
            lblId.TabIndex = 0;
            lblId.Text = "Mã sinh viên";
            lblId.Click += lblId_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblHoTen.Location = new Point(40, 90);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(80, 30);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ tên";
            lblHoTen.Click += lblHoTen_Click;
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblDiem.Location = new Point(40, 137);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(64, 30);
            lblDiem.TabIndex = 2;
            lblDiem.Text = "Điểm";
            lblDiem.Click += lblDiem_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.MediumSeaGreen;
            btnThem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnThem.Location = new Point(424, 145);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(158, 37);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += button1_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Gold;
            btnSua.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnSua.Location = new Point(424, 40);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(158, 37);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.IndianRed;
            btnXoa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnXoa.Location = new Point(603, 40);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(158, 37);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.SkyBlue;
            btnHienThi.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnHienThi.Location = new Point(424, 88);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(158, 37);
            btnHienThi.TabIndex = 6;
            btnHienThi.Text = "Hiển thị";
            btnHienThi.UseVisualStyleBackColor = false;
            btnHienThi.Click += btnHienThi_Click;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.MediumOrchid;
            btnLoc.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnLoc.Location = new Point(603, 90);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(158, 37);
            btnLoc.TabIndex = 7;
            btnLoc.Text = "Lọc đạt";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(22, 188);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(739, 243);
            dgvStudents.TabIndex = 8;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            // 
            // txtId
            // 
            txtId.Location = new Point(184, 47);
            txtId.Name = "txtId";
            txtId.Size = new Size(220, 23);
            txtId.TabIndex = 9;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(184, 99);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(220, 23);
            txtHoTen.TabIndex = 10;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(184, 145);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(220, 23);
            txtDiem.TabIndex = 11;
            txtDiem.TextChanged += txtDiem_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDiem);
            Controls.Add(txtHoTen);
            Controls.Add(txtId);
            Controls.Add(dgvStudents);
            Controls.Add(btnLoc);
            Controls.Add(btnHienThi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(lblDiem);
            Controls.Add(lblHoTen);
            Controls.Add(lblId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private Label lblHoTen;
        private Label lblDiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnHienThi;
        private Button btnLoc;
        private DataGridView dgvStudents;
        private TextBox txtId;
        private TextBox txtHoTen;
        private TextBox txtDiem;
    }
}
