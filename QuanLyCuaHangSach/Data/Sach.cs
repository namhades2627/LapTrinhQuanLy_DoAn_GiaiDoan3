using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangSach.Data
{
    public class Sach
    {
        public int ID { get; set; }
        public int TheLoaiID { get; set; }
        public int NhaXuatBanID { get; set; }
        public string MaSach { get; set; } 
        public string TenSach { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; } = new();
        public virtual TheLoai TheLoai { get; set; } = null!;
        public virtual NhaXuatBan NhaXuatBan { get; set; } = null!;
    }
    [NotMapped]
    public class DanhSachSach
    {
        public int ID { get; set; }
        public int TheLoaiID { get; set; }
        public int NhaXuatBanID { get; set; }
        public string TenNXB { get; set; }
        public string TenTheLoai { get; set; }
        public string MaSach { get; set; } 
        public string TenSach { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }
    }
}
