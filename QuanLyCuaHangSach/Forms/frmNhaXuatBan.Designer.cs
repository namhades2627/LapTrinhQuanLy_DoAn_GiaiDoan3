namespace QuanLyCuaHangSach.Forms
{
    partial class frmNhaXuatBan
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            btnTai = new Button();
            btnThoat = new Button();
            txtTenNXB = new TextBox();
            label2 = new Label();
            groupBox1 = new GroupBox();
            txtSDT = new TextBox();
            label4 = new Label();
            txtDiaChi = new TextBox();
            label5 = new Label();
            txtMaKH = new TextBox();
            label3 = new Label();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            btnTim = new Button();
            label1 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            dgvNXB = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            TenNXB = new DataGridViewTextBoxColumn();
            MaNXB = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNXB).BeginInit();
            SuspendLayout();
            // 
            // btnTai
            // 
            btnTai.BackColor = Color.GreenYellow;
            btnTai.ForeColor = Color.Black;
            btnTai.Image = Properties.Resources.loading;
            btnTai.ImageAlign = ContentAlignment.BottomCenter;
            btnTai.Location = new Point(142, 22);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(117, 61);
            btnTai.TabIndex = 6;
            btnTai.Text = "Tải dữ liệu";
            btnTai.TextAlign = ContentAlignment.TopCenter;
            btnTai.UseVisualStyleBackColor = false;
            btnTai.Click += btnTai_Click;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = Color.Black;
            btnThoat.Image = Properties.Resources.logout;
            btnThoat.ImageAlign = ContentAlignment.TopCenter;
            btnThoat.Location = new Point(275, 22);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(117, 61);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.BottomCenter;
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // txtTenNXB
            // 
            txtTenNXB.Location = new Point(93, 89);
            txtTenNXB.Name = "txtTenNXB";
            txtTenNXB.Size = new Size(148, 34);
            txtTenNXB.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(10, 89);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 0;
            label2.Text = "Tên NXB:";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtMaKH);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenNXB);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(512, 143);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN THỂ LOẠI";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(327, 33);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(148, 34);
            txtSDT.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(248, 33);
            label4.Name = "label4";
            label4.Size = new Size(50, 28);
            label4.TabIndex = 6;
            label4.Text = "SDT:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(327, 89);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(148, 34);
            txtDiaChi.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(248, 89);
            label5.Name = "label5";
            label5.Size = new Size(75, 28);
            label5.TabIndex = 4;
            label5.Text = "Địa chỉ:";
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(93, 33);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(148, 34);
            txtMaKH.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(10, 33);
            label3.Name = "label3";
            label3.Size = new Size(87, 28);
            label3.TabIndex = 2;
            label3.Text = "Mã NXB:";
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightGray;
            btnHuy.ForeColor = Color.Black;
            btnHuy.Image = Properties.Resources.cancel;
            btnHuy.ImageAlign = ContentAlignment.TopCenter;
            btnHuy.Location = new Point(198, 134);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(86, 61);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.TextAlign = ContentAlignment.BottomCenter;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.LightGreen;
            btnLuu.ForeColor = Color.Black;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.TopCenter;
            btnLuu.Location = new Point(45, 134);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 61);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.BottomCenter;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightCoral;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.TopCenter;
            btnXoa.Location = new Point(351, 39);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 61);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.TextAlign = ContentAlignment.BottomCenter;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.LightYellow;
            btnSua.ForeColor = Color.Black;
            btnSua.Image = Properties.Resources.pen;
            btnSua.ImageAlign = ContentAlignment.TopCenter;
            btnSua.Location = new Point(198, 39);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 61);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.BottomCenter;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(192, 255, 255);
            btnThem.ForeColor = Color.Black;
            btnThem.Image = Properties.Resources.add2;
            btnThem.ImageAlign = ContentAlignment.TopCenter;
            btnThem.Location = new Point(45, 39);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 61);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.BottomCenter;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.ForeColor = Color.White;
            groupBox2.Location = new Point(550, 67);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(495, 236);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "CHỨC NĂNG";
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.DeepSkyBlue;
            btnTim.ForeColor = Color.Black;
            btnTim.Image = Properties.Resources.search;
            btnTim.ImageAlign = ContentAlignment.BottomCenter;
            btnTim.Location = new Point(351, 134);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(86, 61);
            btnTim.TabIndex = 8;
            btnTim.Text = "Tìm";
            btnTim.TextAlign = ContentAlignment.TopCenter;
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Image = Properties.Resources.bg5;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1051, 46);
            label1.TabIndex = 4;
            label1.Text = "QUẢN LÝ NHÀ XUẤT BẢN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(btnTai);
            groupBox3.Controls.Add(btnThoat);
            groupBox3.Font = new Font("Segoe UI", 12F);
            groupBox3.ForeColor = Color.White;
            groupBox3.Location = new Point(12, 216);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(512, 87);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "TÁC VỤ KHÁC";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvNXB);
            groupBox4.Font = new Font("Segoe UI", 12F);
            groupBox4.Location = new Point(0, 321);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1054, 233);
            groupBox4.TabIndex = 8;
            groupBox4.TabStop = false;
            groupBox4.Text = "Danh sách NXB sách";
            // 
            // dgvNXB
            // 
            dgvNXB.AllowUserToAddRows = false;
            dgvNXB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNXB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNXB.BackgroundColor = Color.White;
            dgvNXB.BorderStyle = BorderStyle.None;
            dgvNXB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNXB.Columns.AddRange(new DataGridViewColumn[] { colID, TenNXB, MaNXB, DienThoai, DiaChi });
            dgvNXB.Location = new Point(3, 30);
            dgvNXB.MultiSelect = false;
            dgvNXB.Name = "dgvNXB";
            dgvNXB.RowHeadersVisible = false;
            dgvNXB.RowHeadersWidth = 51;
            dataGridViewCellStyle1.SelectionBackColor = Color.SkyBlue;
            dgvNXB.RowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvNXB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNXB.Size = new Size(1048, 200);
            dgvNXB.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.Visible = false;
            // 
            // TenNXB
            // 
            TenNXB.DataPropertyName = "TenNXB";
            TenNXB.FillWeight = 162.566849F;
            TenNXB.HeaderText = "Tên NXB";
            TenNXB.MinimumWidth = 6;
            TenNXB.Name = "TenNXB";
            // 
            // MaNXB
            // 
            MaNXB.DataPropertyName = "MaNXB";
            MaNXB.HeaderText = "Mã NXB";
            MaNXB.MinimumWidth = 6;
            MaNXB.Name = "MaNXB";
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "SDT";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            // 
            // frmNhaXuatBan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg5;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1051, 553);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "frmNhaXuatBan";
            Text = "Quản lý Nhà xuất bản";
            Load += frmNhaXuatBan_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNXB).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnTai;
        private Button btnThoat;
        private TextBox txtTenNXB;
        private Label label2;
        private GroupBox groupBox1;
        private TextBox txtMaKH;
        private Label label3;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox txtSDT;
        private Label label4;
        private TextBox txtDiaChi;
        private Label label5;
        private Button btnTim;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private DataGridView dgvNXB;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenNXB;
        private DataGridViewTextBoxColumn MaNXB;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
    }
}