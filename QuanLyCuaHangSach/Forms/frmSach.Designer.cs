namespace QuanLyCuaHangSach.Forms
{
    partial class frmSach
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSach));
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            btnTai = new Button();
            imageList1 = new ImageList(components);
            btnNhap = new Button();
            btnXuat = new Button();
            txtMaSach = new TextBox();
            btnThem = new Button();
            label7 = new Label();
            btnSua = new Button();
            cboTheLoai = new ComboBox();
            txtTenSach = new TextBox();
            btnXoa = new Button();
            btnLuu = new Button();
            numSoLuong = new NumericUpDown();
            label4 = new Label();
            btnHuy = new Button();
            btnThoat = new Button();
            numDonGia = new NumericUpDown();
            label2 = new Label();
            txtMoTa = new TextBox();
            label5 = new Label();
            btnTim = new Button();
            label1 = new Label();
            label6 = new Label();
            cboNXB = new ComboBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            dgvSach = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            MaSach = new DataGridViewTextBoxColumn();
            TheLoai = new DataGridViewTextBoxColumn();
            NXB = new DataGridViewTextBoxColumn();
            TenSach = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            btnDoiAnh = new Button();
            picHinhAnh = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(txtMaSach);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(cboTheLoai);
            groupBox1.Controls.Add(txtTenSach);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(numDonGia);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnTim);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cboNXB);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1157, 326);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN SÁCH";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnTai);
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Location = new Point(917, 18);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(224, 176);
            groupBox3.TabIndex = 55;
            groupBox3.TabStop = false;
            groupBox3.Text = "TÁC VỤ KHÁC";
            // 
            // btnTai
            // 
            btnTai.BackColor = Color.FromArgb(0, 192, 0);
            btnTai.Font = new Font("Segoe UI", 11F);
            btnTai.ImageAlign = ContentAlignment.MiddleLeft;
            btnTai.ImageIndex = 7;
            btnTai.ImageList = imageList1;
            btnTai.Location = new Point(33, 129);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(157, 41);
            btnTai.TabIndex = 55;
            btnTai.Text = "Tải dữ liệu";
            btnTai.TextAlign = ContentAlignment.MiddleRight;
            btnTai.UseVisualStyleBackColor = false;
            btnTai.Click += btnTai_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "add.png");
            imageList1.Images.SetKeyName(1, "pen.png");
            imageList1.Images.SetKeyName(2, "delete.png");
            imageList1.Images.SetKeyName(3, "save.png");
            imageList1.Images.SetKeyName(4, "cancel.png");
            imageList1.Images.SetKeyName(5, "logout.png");
            imageList1.Images.SetKeyName(6, "search.png");
            imageList1.Images.SetKeyName(7, "loading.png");
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.YellowGreen;
            btnNhap.Font = new Font("Segoe UI", 11F);
            btnNhap.Location = new Point(33, 29);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(160, 41);
            btnNhap.TabIndex = 40;
            btnNhap.Text = "Nhập";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click_1;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Yellow;
            btnXuat.Font = new Font("Segoe UI", 11F);
            btnXuat.Location = new Point(36, 76);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(157, 41);
            btnXuat.TabIndex = 41;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click_1;
            // 
            // txtMaSach
            // 
            txtMaSach.Location = new Point(134, 36);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new Size(487, 30);
            txtMaSach.TabIndex = 54;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(192, 255, 255);
            btnThem.Font = new Font("Segoe UI", 11F);
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.ImageIndex = 0;
            btnThem.ImageList = imageList1;
            btnThem.Location = new Point(83, 279);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(107, 41);
            btnThem.TabIndex = 31;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.MiddleRight;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(12, 37);
            label7.Name = "label7";
            label7.Size = new Size(77, 23);
            label7.TabIndex = 53;
            label7.Text = "Mã sách:";
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.LightYellow;
            btnSua.Font = new Font("Segoe UI", 11F);
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.ImageIndex = 1;
            btnSua.ImageList = imageList1;
            btnSua.Location = new Point(204, 279);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(107, 41);
            btnSua.TabIndex = 32;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.MiddleRight;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click_1;
            // 
            // cboTheLoai
            // 
            cboTheLoai.FormattingEnabled = true;
            cboTheLoai.Location = new Point(135, 124);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(221, 31);
            cboTheLoai.TabIndex = 30;
            // 
            // txtTenSach
            // 
            txtTenSach.Location = new Point(135, 80);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(487, 30);
            txtTenSach.TabIndex = 44;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.Font = new Font("Segoe UI", 11F);
            btnXoa.ForeColor = Color.Black;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.ImageIndex = 2;
            btnXoa.ImageList = imageList1;
            btnXoa.Location = new Point(325, 279);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(107, 41);
            btnXoa.TabIndex = 34;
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
            btnLuu.ImageList = imageList1;
            btnLuu.Location = new Point(446, 279);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(107, 41);
            btnLuu.TabIndex = 35;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.MiddleRight;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click_1;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(475, 120);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(150, 30);
            numSoLuong.TabIndex = 45;
            numSoLuong.ThousandsSeparator = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(12, 84);
            label4.Name = "label4";
            label4.Size = new Size(79, 23);
            label4.TabIndex = 43;
            label4.Text = "Tên sách:";
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightGray;
            btnHuy.Font = new Font("Segoe UI", 11F);
            btnHuy.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuy.ImageIndex = 4;
            btnHuy.ImageList = imageList1;
            btnHuy.Location = new Point(567, 279);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(107, 41);
            btnHuy.TabIndex = 36;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.TextAlign = ContentAlignment.MiddleRight;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click_1;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 11F);
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.ImageIndex = 5;
            btnThoat.ImageList = imageList1;
            btnThoat.Location = new Point(688, 279);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(107, 41);
            btnThoat.TabIndex = 33;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleRight;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(475, 179);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(150, 30);
            numDonGia.TabIndex = 47;
            numDonGia.ThousandsSeparator = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(387, 124);
            label2.Name = "label2";
            label2.Size = new Size(82, 23);
            label2.TabIndex = 37;
            label2.Text = "Số lượng:";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(134, 227);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(487, 30);
            txtMoTa.TabIndex = 49;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(387, 184);
            label5.Name = "label5";
            label5.Size = new Size(74, 23);
            label5.TabIndex = 46;
            label5.Text = "Đơn giá:";
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.LightBlue;
            btnTim.Enabled = false;
            btnTim.Font = new Font("Segoe UI", 11F);
            btnTim.ImageAlign = ContentAlignment.MiddleLeft;
            btnTim.ImageIndex = 6;
            btnTim.ImageList = imageList1;
            btnTim.Location = new Point(810, 279);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(107, 41);
            btnTim.TabIndex = 39;
            btnTim.Text = "Tìm ";
            btnTim.TextAlign = ContentAlignment.MiddleRight;
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(10, 131);
            label1.Name = "label1";
            label1.Size = new Size(74, 23);
            label1.TabIndex = 29;
            label1.Text = "Thể loại:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(9, 225);
            label6.Name = "label6";
            label6.Size = new Size(98, 23);
            label6.TabIndex = 48;
            label6.Text = "Mô tả sách:";
            // 
            // cboNXB
            // 
            cboNXB.FormattingEnabled = true;
            cboNXB.Items.AddRange(new object[] { "Asus", "Apple", "Samsung", "Xiaomi", "Dell" });
            cboNXB.Location = new Point(135, 179);
            cboNXB.Name = "cboNXB";
            cboNXB.Size = new Size(221, 31);
            cboNXB.TabIndex = 42;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(10, 178);
            label3.Name = "label3";
            label3.Size = new Size(118, 23);
            label3.TabIndex = 38;
            label3.Text = "Nhà xuất bản:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvSach);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Segoe UI", 11F);
            groupBox2.Location = new Point(0, 332);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1157, 221);
            groupBox2.TabIndex = 52;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách sách";
            // 
            // dgvSach
            // 
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.AllowUserToResizeColumns = false;
            dgvSach.AllowUserToResizeRows = false;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.Columns.AddRange(new DataGridViewColumn[] { colID, MaSach, TheLoai, NXB, TenSach, SoLuong, DonGia, HinhAnh });
            dgvSach.Dock = DockStyle.Fill;
            dgvSach.Location = new Point(3, 28);
            dgvSach.MultiSelect = false;
            dgvSach.Name = "dgvSach";
            dgvSach.ReadOnly = true;
            dgvSach.RowHeadersVisible = false;
            dgvSach.RowHeadersWidth = 51;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new Size(1151, 190);
            dgvSach.TabIndex = 0;
            dgvSach.CellFormatting += dgvSach_CellFormatting;
            dgvSach.DataError += dgvSach_DataError;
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
            // MaSach
            // 
            MaSach.DataPropertyName = "MaSach";
            MaSach.HeaderText = "Mã sách";
            MaSach.MinimumWidth = 6;
            MaSach.Name = "MaSach";
            MaSach.ReadOnly = true;
            // 
            // TheLoai
            // 
            TheLoai.DataPropertyName = "TenTheLoai";
            TheLoai.HeaderText = "Thể loại";
            TheLoai.MinimumWidth = 6;
            TheLoai.Name = "TheLoai";
            TheLoai.ReadOnly = true;
            // 
            // NXB
            // 
            NXB.DataPropertyName = "TenNXB";
            NXB.HeaderText = "Nhà xuất bản";
            NXB.MinimumWidth = 6;
            NXB.Name = "NXB";
            NXB.ReadOnly = true;
            // 
            // TenSach
            // 
            TenSach.DataPropertyName = "TenSach";
            TenSach.HeaderText = "Tên sách";
            TenSach.MinimumWidth = 6;
            TenSach.Name = "TenSach";
            TenSach.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn giá ";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            DonGia.ReadOnly = true;
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Font = new Font("Segoe UI", 11F);
            btnDoiAnh.Location = new Point(712, 200);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(167, 36);
            btnDoiAnh.TabIndex = 51;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click_1;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BackgroundImageLayout = ImageLayout.Zoom;
            picHinhAnh.Location = new Point(712, 18);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(167, 176);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 50;
            picHinhAnh.TabStop = false;
            // 
            // frmSach
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightYellow;
            ClientSize = new Size(1157, 553);
            Controls.Add(groupBox2);
            Controls.Add(btnDoiAnh);
            Controls.Add(picHinhAnh);
            Controls.Add(groupBox1);
            Name = "frmSach";
            Text = "Quản lý sách";
            Load += frmSach_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button btnThem;
        private Button btnSua;
        private ComboBox cboTheLoai;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThoat;
        private NumericUpDown numDonGia;
        private Label label2;
        private TextBox txtMoTa;
        private Label label5;
        private Button btnTim;
        private Label label1;
        private Label label6;
        private Button btnNhap;
        private Button btnXuat;
        private ComboBox cboNXB;
        private Label label3;
        private TextBox txtMaSach;
        private Label label7;
        private GroupBox groupBox2;
        private DataGridView dgvSach;
        private Button btnDoiAnh;
        private PictureBox picHinhAnh;
        private NumericUpDown numSoLuong;
        private TextBox txtTenSach;
        private Label label4;
        private ImageList imageList1;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn MaSach;
        private DataGridViewTextBoxColumn TheLoai;
        private DataGridViewTextBoxColumn NXB;
        private DataGridViewTextBoxColumn TenSach;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewImageColumn HinhAnh;
        private Button btnTai;
        private GroupBox groupBox3;
    }
}