using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangSach.Data
{
    public class TheLoai
    {
        [Key]
        public int ID { get; set; } 

        [Required, StringLength(100)]
        public string TenTheLoai { get; set; }

        public virtual ObservableCollectionListSource<Sach> Sach { get; set; }
    }
}
