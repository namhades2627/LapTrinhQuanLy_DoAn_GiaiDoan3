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

namespace QuanLyCuaHangSach.Forms
{
    public partial class frmKhachHang : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtMaKH.Enabled = giaTri;
            txtTenKH.Enabled = giaTri;
            txtSDT.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgvKhachHang.AutoGenerateColumns = false;

            var listkh = context.KhachHang.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listkh;

            dgvKhachHang.DataSource = bindingSource;

            txtMaKH.DataBindings.Clear();
            txtTenKH.DataBindings.Clear();
            txtSDT.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();

            txtMaKH.DataBindings.Add("Text", bindingSource, "MaKH", true, DataSourceUpdateMode.Never);
            txtTenKH.DataBindings.Add("Text", bindingSource, "HoTen", true, DataSourceUpdateMode.Never);
            txtSDT.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.Never);
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            txtMaKH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);
                id = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["colID"].Value.ToString());
                txtMaKH.Focus();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Xác nhận xóa khách hàng này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["colID"].Value.ToString());
                KhachHang kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                    context.SaveChanges();
                    LoadData();
                }
            }
            BatTatChucNang(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhà khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (xuLyThem)
            {
                KhachHang kh = new KhachHang
                {
                    MaKH = txtMaKH.Text,
                    HoTen = txtTenKH.Text,
                    DienThoai = txtSDT.Text,
                    DiaChi = txtDiaChi.Text
                };
                context.KhachHang.Add(kh);
            }
            else
            {
                KhachHang kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    kh.MaKH = txtMaKH.Text;
                    kh.HoTen = txtTenKH.Text;
                    kh.DienThoai = txtSDT.Text;
                    kh.DiaChi = txtDiaChi.Text;
                    context.KhachHang.Update(kh);
                }
            }

            context.SaveChanges();
            LoadData();
            BatTatChucNang(false);
            MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaKH.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData();
                return;
            }

            var ketQua = context.KhachHang
                                .Where(n => n.HoTen.ToLower().Contains(tuKhoa) || n.MaKH.ToLower().Contains(tuKhoa))
                                .ToList();

            if (ketQua.Count > 0)
            {
                BindingSource bs = new BindingSource();
                bs.DataSource = ketQua;
                dgvKhachHang.DataSource = bs;


                txtMaKH.DataBindings.Clear();
                txtTenKH.DataBindings.Clear();
                txtSDT.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();

                txtMaKH.DataBindings.Add("Text", bs, "MaKH", true, DataSourceUpdateMode.Never);
                txtTenKH.DataBindings.Add("Text", bs, "HoTen", true, DataSourceUpdateMode.Never);
                txtSDT.DataBindings.Add("Text", bs, "DienThoai", true, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Add("Text", bs, "DiaChi", true, DataSourceUpdateMode.Never);
            }

            else
            {
                MessageBox.Show("Không tìm thấy khách hàng có mã: " + tuKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
