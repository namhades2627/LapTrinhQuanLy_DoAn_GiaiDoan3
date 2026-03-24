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
    public partial class frmTheLoai : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        bool xuLyThem = false;
        int id;
        private void BatTatChucNang(bool giaTri)
        {

            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtTenTheLoai.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        public frmTheLoai()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            var listTheLoai = context.TheLoai.ToList();


            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listTheLoai;

            dgvTheLoai.DataSource = bindingSource;

            txtTenTheLoai.DataBindings.Clear();
            txtTenTheLoai.DataBindings.Add("Text", bindingSource, "TenTheLoai", true, DataSourceUpdateMode.Never);
        }
        private void frmTheLoai_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenTheLoai.Clear();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTheLoai.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại cần sửa!", "Thông báo");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvTheLoai.CurrentRow.Cells["ID"].Value.ToString());
            txtTenTheLoai.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenTheLoai.Text))
                MessageBox.Show("Vui lòng nhập tên thể loại sách?", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                if (xuLyThem)
                {
                    TheLoai tl = new TheLoai();
                    tl.TenTheLoai = txtTenTheLoai.Text;
                    context.TheLoai.Add(tl);
                    context.SaveChanges();
                }
                else
                {
                    TheLoai tl = context.TheLoai.Find(id);
                    if (tl != null)
                    {
                        tl.TenTheLoai = txtTenTheLoai.Text;
                        context.TheLoai.Update(tl);
                        context.SaveChanges();
                    }
                }
                LoadData();
                BatTatChucNang(false);
                MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTheLoai.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thể loại cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Xác nhận xóa thể loại?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvTheLoai.CurrentRow.Cells["ID"].Value.ToString());
                TheLoai lsp = context.TheLoai.Find(id);
                if (lsp != null)
                {
                    context.TheLoai.Remove(lsp);
                }
                context.SaveChanges();
                frmTheLoai_Load(sender, e);
            }
            BatTatChucNang(true);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            LoadData();
            BatTatChucNang(false);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenTheLoai.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData();
                return;
            }

            var ketQua = context.TheLoai
                                .Where(tl => tl.TenTheLoai.ToLower().Contains(tuKhoa))
                                .ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ketQua;

            dgvTheLoai.DataSource = bindingSource;

            txtTenTheLoai.DataBindings.Clear();
            txtTenTheLoai.DataBindings.Add("Text", bindingSource, "TenTheLoai", true, DataSourceUpdateMode.Never);
        }
    }
}
