using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Perfume.Models
{
    public class ThanhToanVM
    {
        [Required(ErrorMessage = "Bạn phải nhập tên người nhận!")]
        public string TenNguoiNhan { get; set; }
        [Required(ErrorMessage = "Bạn phải nhập địa chỉ nhận hàng!")]
        public string DiaChiNhan { get; set; }
        [Required(ErrorMessage = "Bạn phải nhập số điện thoại nhận hàng!")]
        public string SoDienThoai { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }
}