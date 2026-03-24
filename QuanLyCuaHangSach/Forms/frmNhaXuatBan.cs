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
    public partial class frmNhaXuatBan : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtMaKH.Enabled = giaTri;
            txtTenNXB.Enabled = giaTri;
            txtSDT.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public frmNhaXuatBan()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgvNXB.AutoGenerateColumns = false;

            var listNXB = context.NhaXuatBan.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listNXB;

            dgvNXB.DataSource = bindingSource;

            txtMaKH.DataBindings.Clear();
            txtTenNXB.DataBindings.Clear();
            txtSDT.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();

            txtMaKH.DataBindings.Add("Text", bindingSource, "MaNXB", true, DataSourceUpdateMode.Never);
            txtTenNXB.DataBindings.Add("Text", bindingSource, "TenNXB", true, DataSourceUpdateMode.Never);
            txtSDT.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.Never);
        }

        private void frmNhaXuatBan_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMaKH.Clear();
            txtTenNXB.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            txtMaKH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNXB.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);
                id = Convert.ToInt32(dgvNXB.CurrentRow.Cells["colID"].Value.ToString());
                txtMaKH.Focus();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNXB.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Xác nhận xóa nhà xuất bản này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvNXB.CurrentRow.Cells["colID"].Value.ToString());
                NhaXuatBan nxb = context.NhaXuatBan.Find(id);
                if (nxb != null)
                {
                    context.NhaXuatBan.Remove(nxb);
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
                MessageBox.Show("Vui lòng nhập mã nhà xuất bản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (xuLyThem)
            {
                NhaXuatBan nxb = new NhaXuatBan
                {
                    MaNXB = txtMaKH.Text,
                    TenNXB = txtTenNXB.Text,
                    DienThoai = txtSDT.Text,
                    DiaChi = txtDiaChi.Text
                };
                context.NhaXuatBan.Add(nxb);
            }
            else
            {
                NhaXuatBan nxb = context.NhaXuatBan.Find(id);
                if (nxb != null)
                {
                    nxb.MaNXB = txtMaKH.Text;
                    nxb.TenNXB = txtTenNXB.Text;
                    nxb.DienThoai = txtSDT.Text;
                    nxb.DiaChi = txtDiaChi.Text;
                    context.NhaXuatBan.Update(nxb);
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

            var ketQua = context.NhaXuatBan
                                .Where(n => n.TenNXB.ToLower().Contains(tuKhoa) || n.MaNXB.ToLower().Contains(tuKhoa))
                                .ToList();

            if (ketQua.Count > 0)
            {
                BindingSource bs = new BindingSource();
                bs.DataSource = ketQua;
                dgvNXB.DataSource = bs;


                txtMaKH.DataBindings.Clear();
                txtTenNXB.DataBindings.Clear();
                txtSDT.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();

                txtMaKH.DataBindings.Add("Text", bs, "MaNXB", true, DataSourceUpdateMode.Never);
                txtTenNXB.DataBindings.Add("Text", bs, "TenNXB", true, DataSourceUpdateMode.Never);
                txtSDT.DataBindings.Add("Text", bs, "DienThoai", true, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Add("Text", bs, "DiaChi", true, DataSourceUpdateMode.Never);
            }

            else
            {
                MessageBox.Show("Không tìm thấy nhà xuất bản có mã: " + tuKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
