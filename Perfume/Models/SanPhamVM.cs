using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Perfume.Models
{
    public class SanPhamVM
    {
        public SanPham SanPham { get; set; }
        public BienTheSanPham BienThe { get; set; }
        public int SoDanhGia { get; set; }
        public double DiemTrungBinh { get; set; }
        public int TongDaBan { get; set; }
    }
}