using QuanLyCuaHangSach.Data;
using System;
using ClosedXML.Excel;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangSach.Forms
{
    public partial class frmSach : Form
    {

        QLCHSDbContext context = new QLCHSDbContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Images");

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            cboNXB.Enabled = giaTri;
            cboTheLoai.Enabled = giaTri;
            txtMaSach.Enabled = giaTri;
            txtTenSach.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTim.Enabled = true;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        public void LayTheLoaiVaoComboBox()
        {
            cboTheLoai.DataSource = context.TheLoai.ToList();
            cboTheLoai.ValueMember = "ID";
            cboTheLoai.DisplayMember = "TenTheLoai";
        }

        public void LayNhaXuatBanVaoComboBox()
        {
            cboNXB.DataSource = context.NhaXuatBan.ToList();
            cboNXB.ValueMember = "ID";
            cboNXB.DisplayMember = "TenNXB";
        }
        public frmSach()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgvSach.AutoGenerateColumns = false;
            var listSach = context.Sach.Select(s => new DanhSachSach
            {
                ID = s.ID,
                MaSach = s.MaSach,
                TenSach = s.TenSach,
                TheLoaiID = s.TheLoaiID,
                NhaXuatBanID = s.NhaXuatBanID,
                TenTheLoai = s.TheLoai.TenTheLoai,
                TenNXB = s.NhaXuatBan.TenNXB,
                SoLuong = s.SoLuong,
                DonGia = s.DonGia,
                HinhAnh = s.HinhAnh,
                MoTa = s.MoTa
            }).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = listSach;
            dgvSach.DataSource = bs;


            txtMaSach.DataBindings.Clear();
            txtTenSach.DataBindings.Clear();
            txtMoTa.DataBindings.Clear();
            numSoLuong.DataBindings.Clear();
            numDonGia.DataBindings.Clear();
            cboTheLoai.DataBindings.Clear();
            cboNXB.DataBindings.Clear();

            txtMaSach.DataBindings.Add("Text", bs, "MaSach", true, DataSourceUpdateMode.Never);
            txtTenSach.DataBindings.Add("Text", bs, "TenSach", true, DataSourceUpdateMode.Never);
            txtMoTa.DataBindings.Add("Text", bs, "MoTa", true, DataSourceUpdateMode.Never);
            numSoLuong.DataBindings.Add("Value", bs, "SoLuong", true, DataSourceUpdateMode.Never);
            numDonGia.DataBindings.Add("Value", bs, "DonGia", true, DataSourceUpdateMode.Never);
            cboTheLoai.DataBindings.Add("SelectedValue", bs, "TheLoaiID", true, DataSourceUpdateMode.Never);
            cboNXB.DataBindings.Add("SelectedValue", bs, "NhaXuatBanID", true, DataSourceUpdateMode.Never);

            bs.PositionChanged += (s, e) => { HienThiAnh(); };
            HienThiAnh();
        }

        private void HienThiAnh()
        {
            if (dgvSach.CurrentRow != null)
            {
                var item = dgvSach.CurrentRow.DataBoundItem as DanhSachSach;

                if (item != null && !string.IsNullOrEmpty(item.HinhAnh))
                {
                    string fullPath = Path.Combine(imagesFolder, item.HinhAnh);

                    if (File.Exists(fullPath))
                    {
                        byte[] bytes = File.ReadAllBytes(fullPath);
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            picHinhAnh.Image = Image.FromStream(ms);
                        }
                        return;
                    }
                }
            }

            picHinhAnh.Image = null;
        }

        private void dgvSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSach.Columns[e.ColumnIndex].Name == "HinhAnh" || dgvSach.Columns[e.ColumnIndex].DataPropertyName == "HinhAnh")
            {
                if (e.Value != null && !string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    string fullPath = Path.Combine(imagesFolder, e.Value.ToString());

                    if (File.Exists(fullPath))
                    {
                        byte[] bytes = File.ReadAllBytes(fullPath);
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            Image image = Image.FromStream(ms);
                            e.Value = new Bitmap(image, 80, 40);
                        }

                        e.FormattingApplied = true;
                    }
                    else
                    {
                        e.Value = null;
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void frmSach_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            LayTheLoaiVaoComboBox();
            LayNhaXuatBanVaoComboBox();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboTheLoai.Text = "";
            cboNXB.Text = "";
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
            picHinhAnh.Tag = null;
            txtMaSach.Focus();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo");
                return;
            }

            xuLyThem = false;
            id = Convert.ToInt32(dgvSach.CurrentRow.Cells["colID"].Value);

            BatTatChucNang(true);
            picHinhAnh.Tag = null;
            txtMaSach.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa sách này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvSach.CurrentRow.Cells["colID"].Value.ToString());
                Sach sa = context.Sach.Find(id);
                if (sa != null)
                {
                    context.Sach.Remove(sa);
                    context.SaveChanges();
                    frmSach_Load(sender, e);
                }
            }
            BatTatChucNang(true);
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text))
                MessageBox.Show("Vui lòng nhập mã sách .", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSach.Text))
                MessageBox.Show("Vui lòng nhập tên sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboTheLoai.Text))
                MessageBox.Show("Vui lòng chọn thể loại sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboNXB.Text))
                MessageBox.Show("Vui lòng chọn nhà xuất bản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    if (xuLyThem)
                    {
                        Sach sa = new Sach
                        {
                            MaSach = txtMaSach.Text.Trim(),
                            TenSach = txtTenSach.Text.Trim(),
                            TheLoaiID = Convert.ToInt32(cboTheLoai.SelectedValue),
                            NhaXuatBanID = Convert.ToInt32(cboNXB.SelectedValue),
                            SoLuong = (int)numSoLuong.Value,
                            DonGia = (int)numDonGia.Value,
                            MoTa = txtMoTa.Text.Trim(),
                            HinhAnh = picHinhAnh.Tag?.ToString()
                        };
                        context.Sach.Add(sa);
                    }
                    else
                    {
                        Sach sa = context.Sach.Find(id);
                        if (sa != null)
                        {
                            sa.MaSach = txtMaSach.Text.Trim();
                            sa.TenSach = txtTenSach.Text.Trim();
                            sa.TheLoaiID = Convert.ToInt32(cboTheLoai.SelectedValue);
                            sa.NhaXuatBanID = Convert.ToInt32(cboNXB.SelectedValue);
                            sa.SoLuong = (int)numSoLuong.Value;
                            sa.DonGia = (int)numDonGia.Value;
                            sa.MoTa = txtMoTa.Text.Trim();

                            if (picHinhAnh.Tag != null)
                            {
                                sa.HinhAnh = picHinhAnh.Tag.ToString();
                            }
                            context.Sach.Update(sa);
                        }
                    }

                    context.SaveChanges();
                    MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    BatTatChucNang(false);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            BatTatChucNang(false);

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTim_Click_1(object sender, EventArgs e)
        {
            string maTim = txtMaSach.Text.Trim();
            if (string.IsNullOrEmpty(maTim))
            {
                LoadData();
                return;
            }

            var ketQua = context.Sach.Where(s => s.MaSach == maTim).Select(s => new DanhSachSach
            {
                ID = s.ID,
                MaSach = s.MaSach,
                TenSach = s.TenSach,
                TenTheLoai = s.TheLoai.TenTheLoai,
                TenNXB = s.NhaXuatBan.TenNXB,
                SoLuong = s.SoLuong,
                DonGia = s.DonGia,
                HinhAnh = s.HinhAnh,
                MoTa = s.MoTa,
                TheLoaiID = s.TheLoaiID,
                NhaXuatBanID = s.NhaXuatBanID
            }).ToList();

            if (ketQua.Count > 0)
            {
                BindingSource bs = new BindingSource { DataSource = ketQua };
                dgvSach.DataSource = bs;
            }
            else
            {
                MessageBox.Show("Không tìm thấy mã sách này!");
            }

        }

        private void btnNhap_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Workbook|*.xlsx" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook(ofd.FileName))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                        int countSuccess = 0;
                        foreach (var row in rows)
                        {

                            string tenTL = row.Cell(4).Value.ToString();
                            string tenNXB = row.Cell(5).Value.ToString();

                            var theLoai = context.TheLoai.FirstOrDefault(t => t.TenTheLoai == tenTL);
                            var nhaXB = context.NhaXuatBan.FirstOrDefault(n => n.TenNXB == tenNXB);

                            if (theLoai != null && nhaXB != null)
                            {
                                var sachMoi = new Data.Sach
                                {
                                    MaSach = row.Cell(2).Value.ToString(),
                                    TenSach = row.Cell(3).Value.ToString(),
                                    TheLoaiID = theLoai.ID,
                                    NhaXuatBanID = nhaXB.ID,
                                    SoLuong = int.TryParse(row.Cell(6).Value.ToString(), out int sl) ? sl : 0,
                                    DonGia = int.TryParse(row.Cell(7).Value.ToString(), out int dg) ? dg : 0,
                                    HinhAnh = row.Cell(8).Value.ToString(),
                                    MoTa = row.Cell(9).Value.ToString()
                                };

                                context.Sach.Add(sachMoi);
                                countSuccess++;
                            }
                        }

                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show($"Nhập thành công {countSuccess} dòng dữ liệu!", "Thành công");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi định dạng file hoặc dữ liệu: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnXuat_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "DanhSachSach.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var source = (List<DanhSachSach>)((BindingSource)dgvSach.DataSource).DataSource;

                    var dataToExport = source.Select(s => new
                    {
                        MaSach = s.MaSach,
                        TenSach = s.TenSach,
                        TheLoai = s.TenTheLoai,
                        NhaXuatBan = s.TenNXB,
                        SoLuong = s.SoLuong,
                        DonGia = s.DonGia,
                        HinhAnh = s.HinhAnh,
                        MoTa = s.MoTa
                    }).ToList();

                    using (var workbook = new XLWorkbook())
                    {
                        var sheet = workbook.Worksheets.Add("Sách");

                        sheet.Cell(1, 1).InsertTable(dataToExport);
                        sheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất dữ liệu thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }

        }

        private void btnDoiAnh_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(openFileDialog.FileName);

                string newImageName = Guid.NewGuid().ToString("N") + ext;

                string fileSavePath = Path.Combine(imagesFolder, newImageName);

                File.Copy(openFileDialog.FileName, fileSavePath, true);

                byte[] bytes = File.ReadAllBytes(fileSavePath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    picHinhAnh.Image = Image.FromStream(ms);
                }

                picHinhAnh.Tag = newImageName;
            }
            btnLuu.Enabled = true;
            btnHuy.Enabled = true;

            xuLyThem = false;
            if (dgvSach.CurrentRow != null)
            {
                id = Convert.ToInt32(dgvSach.CurrentRow.Cells["colID"].Value);
            }
        }

        private void dgvSach_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            LoadData();
            BatTatChucNang(false);
        }
    }
}
