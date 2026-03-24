using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangSach.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public string MaHD { get; set; }
        public int NhanVienID { get; set; }
        public int KhachHangID { get; set; }
        public DateTime NgayLap { get; set; }
        public string? GhiChu { get; set; }
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; } = new();
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
    }

    [NotMapped]
    public class DanhSachHoaDon
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public string NhanVien { get; set; } 
        public int KhachHangID { get; set; }
        public string KhachHang { get; set; } 
        public DateTime NgayLap { get; set; }
        public string? GhiChu { get; set; }
        public string? ChiTiet { get; set; } 
        public double? TongTien { get; set; }
    }
}
