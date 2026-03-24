namespace QuanLyCuaHangSach.Forms
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            cboChucVu = new ComboBox();
            txtMatKhau = new TextBox();
            txtTaiKhoan = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtMaNV = new TextBox();
            label7 = new Label();
            txtDiaChi = new TextBox();
            label3 = new Label();
            txtDienThoai = new TextBox();
            label2 = new Label();
            txtTenNV = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnTai = new Button();
            btnHuy = new Button();
            btnNhap = new Button();
            btnXuat = new Button();
            btnThoat = new Button();
            btnTim = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox3 = new GroupBox();
            dgvNhanVien = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            MaNV = new DataGridViewTextBoxColumn();
            TenNV = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            TaiKhoan = new DataGridViewTextBoxColumn();
            ChucVu = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboChucVu);
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(txtTaiKhoan);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtMaNV);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtDienThoai);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTenNV);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(-1, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(602, 242);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN NHÂN VIÊN";
            // 
            // cboChucVu
            // 
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboChucVu.Location = new Point(433, 117);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(138, 31);
            cboChucVu.TabIndex = 36;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(433, 70);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(138, 30);
            txtMatKhau.TabIndex = 35;
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Location = new Point(433, 29);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(138, 30);
            txtTaiKhoan.TabIndex = 34;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(305, 117);
            label6.Name = "label6";
            label6.Size = new Size(76, 23);
            label6.TabIndex = 33;
            label6.Text = "Chức vụ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(305, 73);
            label5.Name = "label5";
            label5.Size = new Size(86, 23);
            label5.TabIndex = 32;
            label5.Text = "Mật khẩu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(305, 29);
            label4.Name = "label4";
            label4.Size = new Size(86, 23);
            label4.TabIndex = 31;
            label4.Text = "Tài khoản:";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(132, 26);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(161, 30);
            txtMaNV.TabIndex = 30;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 29);
            label7.Name = "label7";
            label7.Size = new Size(118, 23);
            label7.TabIndex = 29;
            label7.Text = "Mã nhân viên:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(132, 161);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(161, 30);
            txtDiaChi.TabIndex = 28;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 161);
            label3.Name = "label3";
            label3.Size = new Size(66, 23);
            label3.TabIndex = 27;
            label3.Text = "Địa chỉ:";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(132, 114);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(161, 30);
            txtDienThoai.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 117);
            label2.Name = "label2";
            label2.Size = new Size(93, 23);
            label2.TabIndex = 25;
            label2.Text = "Điện thoại:";
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(132, 70);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(161, 30);
            txtTenNV.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 73);
            label1.Name = "label1";
            label1.Size = new Size(88, 23);
            label1.TabIndex = 23;
            label1.Text = "Họ và tên:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnTai);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(btnNhap);
            groupBox2.Controls.Add(btnXuat);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Font = new Font("Segoe UI", 10F);
            groupBox2.Location = new Point(607, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(474, 231);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "CHỨC NĂNG";
            // 
            // btnTai
            // 
            btnTai.BackColor = Color.FromArgb(0, 192, 0);
            btnTai.Font = new Font("Segoe UI", 11F);
            btnTai.ImageAlign = ContentAlignment.MiddleLeft;
            btnTai.ImageIndex = 7;
            btnTai.Location = new Point(52, 186);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(299, 41);
            btnTai.TabIndex = 56;
            btnTai.Text = "Tải dữ liệu";
            btnTai.UseVisualStyleBackColor = false;
            btnTai.Click += btnTai_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightGray;
            btnHuy.Font = new Font("Segoe UI", 11F);
            btnHuy.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuy.ImageIndex = 4;
            btnHuy.Location = new Point(158, 80);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(89, 41);
            btnHuy.TabIndex = 41;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.TextAlign = ContentAlignment.MiddleRight;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.YellowGreen;
            btnNhap.Font = new Font("Segoe UI", 11F);
            btnNhap.Location = new Point(262, 80);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(89, 41);
            btnNhap.TabIndex = 57;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Yellow;
            btnXuat.Font = new Font("Segoe UI", 11F);
            btnXuat.Location = new Point(262, 139);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(89, 41);
            btnXuat.TabIndex = 58;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = false;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 11F);
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.ImageIndex = 5;
            btnThoat.Location = new Point(158, 136);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(89, 41);
            btnThoat.TabIndex = 40;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleRight;
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.LightBlue;
            btnTim.Enabled = false;
            btnTim.Font = new Font("Segoe UI", 11F);
            btnTim.ImageAlign = ContentAlignment.MiddleLeft;
            btnTim.ImageIndex = 6;
            btnTim.Location = new Point(262, 33);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(89, 41);
            btnTim.TabIndex = 42;
            btnTim.Text = "Tìm ";
            btnTim.TextAlign = ContentAlignment.MiddleRight;
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.Font = new Font("Segoe UI", 11F);
            btnXoa.ForeColor = Color.Black;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.ImageIndex = 2;
            btnXoa.Location = new Point(52, 136);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(89, 41);
            btnXoa.TabIndex = 36;
            btnXoa.Text = "Xóa";
            btnXoa.TextAlign = ContentAlignment.MiddleRight;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.LightGreen;
            btnLuu.Font = new Font("Segoe UI", 11F);
            btnLuu.ForeColor = Color.Black;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.ImageIndex = 3;
            btnLuu.Location = new Point(157, 33);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(89, 41);
            btnLuu.TabIndex = 37;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.MiddleRight;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.LightYellow;
            btnSua.Font = new Font("Segoe UI", 11F);
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.ImageIndex = 1;
            btnSua.Location = new Point(52, 80);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(89, 41);
            btnSua.TabIndex = 33;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.MiddleRight;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(192, 255, 255);
            btnThem.Font = new Font("Segoe UI", 11F);
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.ImageIndex = 0;
            btnThem.Location = new Point(52, 33);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(89, 41);
            btnThem.TabIndex = 32;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.MiddleRight;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvNhanVien);
            groupBox3.Font = new Font("Segoe UI", 10F);
            groupBox3.Location = new Point(-1, 249);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1082, 174);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách nhân viên";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.AllowUserToResizeColumns = false;
            dgvNhanVien.AllowUserToResizeRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Columns.AddRange(new DataGridViewColumn[] { colID, MaNV, TenNV, DienThoai, DiaChi, TaiKhoan, ChucVu });
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(3, 26);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(1076, 145);
            dgvNhanVien.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            colID.Visible = false;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã nhân viên";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            // 
            // TenNV
            // 
            TenNV.DataPropertyName = "HoTen";
            TenNV.HeaderText = "Tên nhân viên";
            TenNV.MinimumWidth = 6;
            TenNV.Name = "TenNV";
            TenNV.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // TaiKhoan
            // 
            TaiKhoan.DataPropertyName = "TaiKhoan";
            TaiKhoan.HeaderText = "Tài khoản";
            TaiKhoan.MinimumWidth = 6;
            TaiKhoan.Name = "TaiKhoan";
            TaiKhoan.ReadOnly = true;
            // 
            // ChucVu
            // 
            ChucVu.DataPropertyName = "ChucVu";
            ChucVu.HeaderText = "Chức vụ";
            ChucVu.MinimumWidth = 6;
            ChucVu.Name = "ChucVu";
            ChucVu.ReadOnly = true;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 421);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanVien";
            Text = "Quản lý nhân viên";
            Load += frmNhanVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtMaNV;
        private Label label7;
        private TextBox txtDiaChi;
        private Label label3;
        private TextBox txtDienThoai;
        private Label label2;
        private TextBox txtTenNV;
        private Label label1;
        private ComboBox cboChucVu;
        private TextBox txtMatKhau;
        private TextBox txtTaiKhoan;
        private Label label6;
        private Label label5;
        private Label label4;
        private GroupBox groupBox2;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThoat;
        private Button btnTim;
        private Button btnTai;
        private Button btnNhap;
        private Button btnXuat;
        private GroupBox groupBox3;
        private DataGridView dgvNhanVien;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn TenNV;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn TaiKhoan;
        private DataGridViewTextBoxColumn ChucVu;
    }
}