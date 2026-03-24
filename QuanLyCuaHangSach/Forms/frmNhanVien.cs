using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.Drawing;
using QuanLyCuaHangSach.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace QuanLyCuaHangSach.Forms
{
    public partial class frmNhanVien : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        bool xuLyThem = false;
        int id;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnTim.Enabled = giaTri;
            txtMaNV.Enabled = giaTri;
            txtTenNV.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTaiKhoan.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboChucVu.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void LoadData()
        {
            dgvNhanVien.AutoGenerateColumns = false;

            var listNV = context.NhanVien.Select(n => new
            {
                n.ID,
                n.MaNV,
                n.HoTen,
                n.DienThoai,
                n.DiaChi,
                n.TaiKhoan,
                n.ChucVu
            }).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = listNV;
            dgvNhanVien.DataSource = bs;

            txtMaNV.DataBindings.Clear();
            txtTenNV.DataBindings.Clear();
            txtDienThoai.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtTaiKhoan.DataBindings.Clear();
            cboChucVu.DataBindings.Clear();
            txtMatKhau.Clear();

            txtMaNV.DataBindings.Add("Text", bs, "MaNV", true, DataSourceUpdateMode.Never);
            txtTenNV.DataBindings.Add("Text", bs, "HoTen", true, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Add("Text", bs, "DienThoai", true, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bs, "DiaChi", true, DataSourceUpdateMode.Never);
            txtTaiKhoan.DataBindings.Add("Text", bs, "TaiKhoan", true, DataSourceUpdateMode.Never);
            cboChucVu.DataBindings.Add("Text", bs, "ChucVu", true, DataSourceUpdateMode.Never);
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            cboChucVu.Items.Clear();
            cboChucVu.Items.AddRange(new string[] { "Quản lý", "Nhân viên" });
            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;

            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtMaNV.Clear();
            txtTenNV.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            cboChucVu.SelectedIndex = 1;

            txtMaNV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            xuLyThem = false;
            id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["colID"].Value);

            BatTatChucNang(true);
            txtMatKhau.Clear();
            txtMaNV.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["colID"].Value);
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                    context.SaveChanges();
                    LoadData();
                }
            }
            BatTatChucNang(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaiKhoan.Focus();
                return;
            }
            if (xuLyThem && string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cho nhân viên mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    NhanVien nv = new NhanVien
                    {
                        MaNV = txtMaNV.Text.Trim(),
                        HoTen = txtTenNV.Text.Trim(),
                        DienThoai = txtDienThoai.Text.Trim(),
                        DiaChi = txtDiaChi.Text.Trim(),
                        TaiKhoan = txtTaiKhoan.Text.Trim(),
                        ChucVu = cboChucVu.Text,

                        MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim())
                    };
                    context.NhanVien.Add(nv);
                }
                else
                {
                    NhanVien nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        nv.MaNV = txtMaNV.Text.Trim();
                        nv.HoTen = txtTenNV.Text.Trim();
                        nv.DienThoai = txtDienThoai.Text.Trim();
                        nv.DiaChi = txtDiaChi.Text.Trim();
                        nv.TaiKhoan = txtTaiKhoan.Text.Trim();
                        nv.ChucVu = cboChucVu.Text;


                        if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        {
                            nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());
                        }
                        context.NhanVien.Update(nv);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Lưu dữ liệu nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaNV.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData();
                return;
            }

            var ketQua = context.NhanVien
                .Where(n => n.HoTen.ToLower().Contains(tuKhoa)
                         || n.MaNV.ToLower().Contains(tuKhoa)
                         || n.TaiKhoan.ToLower().Contains(tuKhoa))
                .Select(n => new
                {
                    n.ID,
                    n.MaNV,
                    n.HoTen,
                    n.DienThoai,
                    n.DiaChi,
                    n.TaiKhoan,
                    n.ChucVu
                }).ToList();

            if (ketQua.Count > 0)
            {
                BindingSource bs = new BindingSource { DataSource = ketQua };
                dgvNhanVien.DataSource = bs;

                txtMaNV.DataBindings.Clear();
                txtTenNV.DataBindings.Clear();
                txtDienThoai.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();
                txtTaiKhoan.DataBindings.Clear();
                cboChucVu.DataBindings.Clear();

                txtMaNV.DataBindings.Add("Text", bs, "MaNV", true, DataSourceUpdateMode.Never);
                txtTenNV.DataBindings.Add("Text", bs, "HoTen", true, DataSourceUpdateMode.Never);
                txtDienThoai.DataBindings.Add("Text", bs, "DienThoai", true, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Add("Text", bs, "DiaChi", true, DataSourceUpdateMode.Never);
                txtTaiKhoan.DataBindings.Add("Text", bs, "TaiKhoan", true, DataSourceUpdateMode.Never);
                cboChucVu.DataBindings.Add("Text", bs, "ChucVu", true, DataSourceUpdateMode.Never);
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên có mã: " + tuKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            LoadData();
            BatTatChucNang(false);
        }
    }
}
