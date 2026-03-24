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
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoTen";
        }
        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoTen";
        }
        public void LaySachVaoComboBox()
        {
            cboSach.DataSource = context.Sach.ToList();
            cboSach.ValueMember = "ID";
            cboSach.DisplayMember = "TenSach";
        }

        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0)
            {

                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboSach.Text = "";
                numSoLuong.Value = 1;
                numDonGia.Value = 0;
            }

            btnLuuHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void CapNhatTongTienHienThi()
        {
            int t = hoaDonChiTiet.Sum(s => s.ThanhTien);
        }

        private void LoadComboBoxes()
        {

            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "ID";

            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "ID";

            cboSach.DataSource = context.Sach.ToList();
            cboSach.DisplayMember = "TenSach";
            cboSach.ValueMember = "ID";
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false; // Đặt dgv trước

            // 1. Tải dữ liệu vào các ComboBox
            LoadComboBoxes();

            // 2. Kiểm tra chế độ Thêm hay Xem/Sửa
            if (id == 0)
            {
                // CHẾ ĐỘ THÊM MỚI
                this.Text = "Lập hóa đơn bán sách mới";
                txtMaHD.Text = ""; // Bạn có thể viết hàm tự sinh mã ở đây
                txtGhiChu.Clear();
                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(); // Giỏ hàng trống
            }
            else
            {
                // CHẾ ĐỘ XEM / SỬA HÓA ĐƠN CŨ
                this.Text = "Chi tiết hóa đơn: " + id;
                txtMaHD.Enabled = false; // Không cho phép sửa mã hóa đơn cũ

                // Load thông tin chung (Master)
                var hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    txtMaHD.Text = hd.MaHD;
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboKhachHang.SelectedValue = hd.KhachHangID;
                    txtGhiChu.Text = hd.GhiChu;

                    // Load chi tiết hóa đơn (Detail) sang lớp ViewModel
                    var dsChiTiet = context.HoaDon_ChiTiet
                        .Where(ct => ct.HoaDonID == id)
                        .Select(ct => new DanhSachHoaDon_ChiTiet
                        {
                            ID = ct.ID,
                            SachID = ct.SachID,
                            TenSach = ct.Sach.TenSach,
                            DonGia = ct.DonGia,
                            SoLuong = ct.SoLuong,
                            ThanhTien = ct.SoLuong * ct.DonGia
                        }).ToList();

                    hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(dsChiTiet);
                }
            }


            dataGridView.DataSource = hoaDonChiTiet;


            CapNhatTongTienHienThi();
            BatTatChucNang();
        }

        private void cboSach_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue != null)
            {
                int idS = (int)cboSach.SelectedValue;
                var s = context.Sach.Find(idS);
                if (s != null)
                {
                    numDonGia.Value = s.DonGia;
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboSach.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi");
                return;
            }

            int idSachChon = (int)cboSach.SelectedValue;

           
            var sachDB = context.Sach.Find(idSachChon);
            if (sachDB == null) return;

            if (sachDB.SoLuong < numSoLuong.Value)
            {
                MessageBox.Show($"Sách '{sachDB.TenSach}' trong kho chỉ còn {sachDB.SoLuong} cuốn, không đủ bán!", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            var sachTrongGio = hoaDonChiTiet.FirstOrDefault(s => s.SachID == idSachChon);

            if (sachTrongGio != null)
            {
                
                sachTrongGio.SoLuong = (short)numSoLuong.Value;
                sachTrongGio.DonGia = (int)numDonGia.Value;
                sachTrongGio.ThanhTien = sachTrongGio.SoLuong * sachTrongGio.DonGia;

               
                hoaDonChiTiet.ResetBindings();
            }
            else
            {
               
                DanhSachHoaDon_ChiTiet item = new DanhSachHoaDon_ChiTiet
                {
                    ID = 0, 
                    SachID = idSachChon,
                    TenSach = cboSach.Text,
                    DonGia = (int)numDonGia.Value,
                    SoLuong = (short)numSoLuong.Value,
                    ThanhTien = (int)(numSoLuong.Value * numDonGia.Value)
                };
                hoaDonChiTiet.Add(item);
            }

            CapNhatTongTienHienThi();
            BatTatChucNang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
              
                var itemSach = (DanhSachHoaDon_ChiTiet)dataGridView.CurrentRow.DataBoundItem;

                if (MessageBox.Show($"Xóa sách '{itemSach.TenSach}' khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                  
                    hoaDonChiTiet.Remove(itemSach);
                    CapNhatTongTienHienThi();
                    BatTatChucNang();
                }
            }
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã hóa đơn.", "Lỗi");
                txtMaHD.Focus();
                return;
            }
            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi");
                return;
            }

           
            foreach (var item in hoaDonChiTiet)
            {
                var sDB = context.Sach.Find(item.SachID);
                if (sDB.SoLuong < item.SoLuong)
                {
                    MessageBox.Show($"Lỗi: Sách '{item.TenSach}' vừa được ai đó mua mất, kho không đủ {item.SoLuong} cuốn. Vui lòng kiểm tra lại giỏ hàng!", "Chốt hóa đơn thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; 
                }
            }

            
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    HoaDon hoaDonDB;

                    if (id == 0)
                    {
                       
                        if (context.HoaDon.Any(h => h.MaHD == txtMaHD.Text.Trim()))
                        {
                            MessageBox.Show("Mã hóa đơn này đã tồn tại, vui lòng nhập mã khác!", "Lỗi trùng mã");
                            return;
                        }

                        
                        hoaDonDB = new HoaDon
                        {
                            MaHD = txtMaHD.Text.Trim(),
                            NhanVienID = (int)cboNhanVien.SelectedValue,
                            KhachHangID = (int)cboKhachHang.SelectedValue,
                            NgayLap = DateTime.Now,
                            GhiChu = txtGhiChu.Text
                        };
                        context.HoaDon.Add(hoaDonDB);
                        context.SaveChanges(); 
                        id = hoaDonDB.ID; 
                    }
                    else
                    {
                        
                        hoaDonDB = context.HoaDon.Find(id);
                        if (hoaDonDB == null) return;

                        hoaDonDB.NhanVienID = (int)cboNhanVien.SelectedValue;
                        hoaDonDB.KhachHangID = (int)cboKhachHang.SelectedValue;
                        hoaDonDB.GhiChu = txtGhiChu.Text;
                      
                        context.HoaDon.Update(hoaDonDB);
                    }
                  
                    foreach (var item in hoaDonChiTiet)
                    {
                        // Chỉ lưu những dòng nào mới (chưa có ID trong SQL)
                        // (Mẹo này giúp form Xem/Sửa không bị lưu trùng lại dữ liệu cũ)
                        if (item.ID == 0)
                        {
                            // a. Thêm vào bảng HoaDon_ChiTiet
                            HoaDon_ChiTiet ct = new HoaDon_ChiTiet
                            {
                                HoaDonID = id, // Gán ID hóa đơn cha
                                SachID = item.SachID,
                                SoLuong = item.SoLuong,
                                DonGia = item.DonGia // Giá bán chốt lúc mua
                            };
                            context.HoaDon_ChiTiet.Add(ct);

                            // b. NGHIỆP VỤ CỰC QUAN TRỌNG: TRỪ SỐ LƯỢNG TỒN KHO SÁCH
                            var sKho = context.Sach.Find(item.SachID);
                            if (sKho != null)
                            {
                                sKho.SoLuong -= item.SoLuong; // Giảm số lượng trong DB
                                context.Sach.Update(sKho);
                            }
                        }
                    }

                   
                    context.SaveChanges();

                  
                    transaction.Commit();

                    MessageBox.Show($"Đã lập hóa đơn '{txtMaHD.Text}' thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form
                }
                catch (Exception ex)
                {
                   
                    transaction.Rollback();
                    MessageBox.Show("Lỗi hệ thống khi lưu hóa đơn: " + ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
