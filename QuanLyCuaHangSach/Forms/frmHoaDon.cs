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
    public partial class frmHoaDon : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            dgvHoaDon.AutoGenerateColumns = false;


            var listHoaDon = context.HoaDon.Select(hd => new DanhSachHoaDon
            {
                ID = hd.ID,
                NhanVienID = hd.NhanVienID,
                NhanVien = hd.NhanVien.HoTen,
                KhachHangID = hd.KhachHangID,
                KhachHang = hd.KhachHang.HoTen,
                NgayLap = hd.NgayLap,
                TongTien = hd.HoaDon_ChiTiet.Sum(ct => (double?)(ct.SoLuong * ct.DonGia)) ?? 0,
                ChiTiet = "Xem / Sửa chi tiết"
            }).OrderByDescending(hd => hd.NgayLap).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = listHoaDon;
            dgvHoaDon.DataSource = bs;
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem/sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["colID"].Value);

            frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(idHD);
            frm.ShowDialog();

            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận xóa toàn bộ hóa đơn này? Các chi tiết sách đã mua trong hóa đơn cũng sẽ bị xóa theo!", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                int idHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["colID"].Value);
                HoaDon hd = context.HoaDon.Find(idHD);

                if (hd != null)
                {
                    try
                    {

                        var chiTiet = context.HoaDon_ChiTiet.Where(c => c.HoaDonID == idHD).ToList();
                        if (chiTiet.Count > 0)
                        {
                            context.HoaDon_ChiTiet.RemoveRange(chiTiet);
                        }

                        context.HoaDon.Remove(hd);
                        context.SaveChanges();

                        MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo");
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet();
            frm.ShowDialog();

            LoadData();
        }
    }
}
