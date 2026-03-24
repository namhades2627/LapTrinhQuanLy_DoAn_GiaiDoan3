namespace QuanLyCuaHangSach.Forms
{
    partial class frmHoaDon_ChiTiet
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
            btnXoa = new Button();
            btnXacNhan = new Button();
            numSoLuong = new NumericUpDown();
            label5 = new Label();
            numDonGia = new NumericUpDown();
            label4 = new Label();
            label6 = new Label();
            cboSach = new ComboBox();
            btnThoat = new Button();
            btnInHoaDon = new Button();
            btnLuuHoaDon = new Button();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            TenSach = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            txtGhiChu = new TextBox();
            cboKhachHang = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            cboNhanVien = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtMaHD = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnXoa
            // 
            btnXoa.BackColor = SystemColors.ButtonFace;
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(782, 68);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(63, 29);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = SystemColors.ButtonFace;
            btnXacNhan.Location = new Point(647, 69);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(108, 28);
            btnXacNhan.TabIndex = 9;
            btnXacNhan.Text = "Xác nhận bán";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(459, 70);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(150, 27);
            numSoLuong.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(459, 37);
            label5.Name = "label5";
            label5.Size = new Size(101, 20);
            label5.TabIndex = 7;
            label5.Text = "Số lượng bán:";
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(282, 69);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(150, 27);
            numDonGia.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(282, 36);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 2;
            label4.Text = "Đơn giá bán:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 36);
            label6.Name = "label6";
            label6.Size = new Size(43, 20);
            label6.TabIndex = 1;
            label6.Text = "Sách:";
            // 
            // cboSach
            // 
            cboSach.FormattingEnabled = true;
            cboSach.Location = new Point(23, 69);
            cboSach.Name = "cboSach";
            cboSach.Size = new Size(239, 28);
            cboSach.TabIndex = 1;
            cboSach.SelectionChangeCommitted += cboSach_SelectionChangeCommitted;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.LightCoral;
            btnThoat.Location = new Point(505, 342);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(116, 29);
            btnThoat.TabIndex = 14;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.BackColor = Color.Azure;
            btnInHoaDon.Location = new Point(383, 342);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(116, 29);
            btnInHoaDon.TabIndex = 13;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = false;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.BackColor = Color.DeepSkyBlue;
            btnLuuHoaDon.Location = new Point(257, 342);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(116, 29);
            btnLuuHoaDon.TabIndex = 12;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = false;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(btnInHoaDon);
            groupBox2.Controls.Add(btnLuuHoaDon);
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhan);
            groupBox2.Controls.Add(numSoLuong);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(numDonGia);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboSach);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(2, 178);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(878, 375);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "THÔNG TIN CHI TIẾT HÓA ĐƠN";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { colID, TenSach, DonGia, SoLuong, ThanhTien });
            dataGridView.Location = new Point(0, 140);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(878, 196);
            dataGridView.TabIndex = 11;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.Visible = false;
            // 
            // TenSach
            // 
            TenSach.DataPropertyName = "TenSach";
            TenSach.HeaderText = "Tên Sách";
            TenSach.MinimumWidth = 6;
            TenSach.Name = "TenSach";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn giá ";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng ";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(152, 121);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(603, 30);
            txtGhiChu.TabIndex = 1;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(516, 36);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(239, 31);
            cboKhachHang.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(421, 36);
            label3.Name = "label3";
            label3.Size = new Size(105, 23);
            label3.TabIndex = 3;
            label3.Text = "Khách hàng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 121);
            label2.Name = "label2";
            label2.Size = new Size(142, 23);
            label2.TabIndex = 2;
            label2.Text = "Ghi chú hóa đơn:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(152, 36);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(239, 31);
            cboNhanVien.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 36);
            label1.Name = "label1";
            label1.Size = new Size(120, 23);
            label1.TabIndex = 1;
            label1.Text = "Nhân viên lập:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMaHD);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(2, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(878, 172);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÔNG TIN HÓA ĐƠN";
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(152, 79);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(239, 30);
            txtMaHD.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 86);
            label7.Name = "label7";
            label7.Size = new Size(107, 23);
            label7.TabIndex = 5;
            label7.Text = "Mã hóa đơn:";
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 553);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHoaDon_ChiTiet";
            Text = "Hóa đơn chi tiết";
            Load += frmHoaDon_ChiTiet_Load;
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnXoa;
        private Button btnXacNhan;
        private NumericUpDown numSoLuong;
        private Label label5;
        private NumericUpDown numDonGia;
        private Label label4;
        private Label label6;
        private ComboBox cboSach;
        private Button btnThoat;
        private Button btnInHoaDon;
        private Button btnLuuHoaDon;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private TextBox txtGhiChu;
        private ComboBox cboKhachHang;
        private Label label3;
        private Label label2;
        private ComboBox cboNhanVien;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenSach;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn ThanhTien;
        private TextBox txtMaHD;
        private Label label7;
    }
}