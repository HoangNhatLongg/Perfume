using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Perfume.Models
{
    public class ThongKeDoanhThuVM
    {
        public decimal TongTien { get; set; }
        public List<string> Labels { get; set; }
        public List<decimal> Data { get; set; }

    }
}