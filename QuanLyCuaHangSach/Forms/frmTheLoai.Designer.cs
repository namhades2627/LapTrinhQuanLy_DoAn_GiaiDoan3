namespace QuanLyCuaHangSach.Forms
{
    partial class frmTheLoai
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtTenTheLoai = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            btnTim = new Button();
            btnTai = new Button();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox3 = new GroupBox();
            dgvTheLoai = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenTheLoai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Image = Properties.Resources.bg5;
            label1.Location = new Point(697, 12);
            label1.Name = "label1";
            label1.Size = new Size(259, 37);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ THỂ LOẠI";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtTenTheLoai);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(495, 143);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN THỂ LOẠI";
            // 
            // txtTenTheLoai
            // 
            txtTenTheLoai.Location = new Point(154, 54);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(295, 34);
            txtTenTheLoai.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(33, 54);
            label2.Name = "label2";
            label2.Size = new Size(115, 28);
            label2.TabIndex = 0;
            label2.Text = "Tên thể loại:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(btnTai);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Font = new Font("Segoe UI", 12F);
            groupBox2.ForeColor = Color.White;
            groupBox2.Location = new Point(12, 161);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(495, 370);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "CHỨC NĂNG";
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.DeepSkyBlue;
            btnTim.ForeColor = Color.Black;
            btnTim.Image = Properties.Resources.search;
            btnTim.ImageAlign = ContentAlignment.BottomCenter;
            btnTim.Location = new Point(177, 256);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(132, 73);
            btnTim.TabIndex = 7;
            btnTim.Text = "Tìm";
            btnTim.TextAlign = ContentAlignment.TopCenter;
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // btnTai
            // 
            btnTai.BackColor = Color.GreenYellow;
            btnTai.ForeColor = Color.Black;
            btnTai.Image = Properties.Resources.loading;
            btnTai.ImageAlign = ContentAlignment.BottomCenter;
            btnTai.Location = new Point(11, 256);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(132, 73);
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
            btnThoat.Location = new Point(352, 144);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(132, 73);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.BottomCenter;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightGray;
            btnHuy.ForeColor = Color.Black;
            btnHuy.Image = Properties.Resources.cancel;
            btnHuy.ImageAlign = ContentAlignment.TopCenter;
            btnHuy.Location = new Point(177, 144);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(132, 73);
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
            btnLuu.Location = new Point(11, 144);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(132, 73);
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
            btnXoa.Location = new Point(352, 41);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(132, 73);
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
            btnSua.Location = new Point(177, 41);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(132, 73);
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
            btnThem.Location = new Point(11, 41);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(132, 73);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.BottomCenter;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvTheLoai);
            groupBox3.Font = new Font("Segoe UI", 12F);
            groupBox3.Location = new Point(513, 52);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(557, 479);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách thể loại sách";
            // 
            // dgvTheLoai
            // 
            dgvTheLoai.AllowUserToAddRows = false;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.BorderStyle = BorderStyle.None;
            dgvTheLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTheLoai.Columns.AddRange(new DataGridViewColumn[] { ID, TenTheLoai });
            dgvTheLoai.Dock = DockStyle.Fill;
            dgvTheLoai.Location = new Point(3, 30);
            dgvTheLoai.MultiSelect = false;
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.RowHeadersVisible = false;
            dgvTheLoai.RowHeadersWidth = 51;
            dataGridViewCellStyle3.SelectionBackColor = Color.SkyBlue;
            dgvTheLoai.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.Size = new Size(551, 446);
            dgvTheLoai.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 37.4331551F;
            ID.HeaderText = "STT";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // TenTheLoai
            // 
            TenTheLoai.DataPropertyName = "TenTheLoai";
            TenTheLoai.FillWeight = 162.566849F;
            TenTheLoai.HeaderText = "Tên thể loại";
            TenTheLoai.MinimumWidth = 6;
            TenTheLoai.Name = "TenTheLoai";
            // 
            // frmTheLoai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = Properties.Resources.bg5;
            ClientSize = new Size(1082, 553);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "frmTheLoai";
            Text = "Quản lý thể loại";
            Load += frmTheLoai_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtTenTheLoai;
        private GroupBox groupBox2;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnTai;
        private GroupBox groupBox3;
        private DataGridView dgvTheLoai;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenTheLoai;
        private Button btnTim;
    }
}