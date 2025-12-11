using Perfume.Helpers;
using Perfume.Models;
using Perfume.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Controllers
{
    public class GioHangController : Controller
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        // GET: GioHang
        public ActionResult GioHang()
        {
            return View();
        }
        private CartService cartService = new CartService();

        public ActionResult ThemGioHang(int maBienThe, int soLuong = 1)
        {
            if (Session["TaiKhoan"] == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập trước";
                return RedirectToAction("DangNhap", "User");
            }

            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;

            cartService.AddToCart(userId, maBienThe, soLuong);

            return RedirectToAction("XemGioHang");
        }

        public ActionResult XemGioHang()
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;
            var cartItems = cartService.GetCartItems(userId);
            if (cartItems == null || !cartItems.Any())
            {
                TempData["CartEmpty"] = "Giỏ hàng của bạn đang trống!";
            }

            return View(cartItems);
        }

        public ActionResult Xoa(int maBienThe)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;
            cartService.RemoveItem(userId, maBienThe);

            return RedirectToAction("XemGioHang");
        }
        [HttpPost]
        public ActionResult CapNhatSoLuong(int maBienThe, int soLuong)
        {

            if (Session["TaiKhoan"] == null)
            {
                return Json(new { status = false });
            }

            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;

            using (var db = new PerfumeEntities1())
            {
                var cart = db.GioHangs.FirstOrDefault(x => x.MaKhachHang == userId);
                if (cart == null)
                {
                    return Json(new { status = false });
                }

                var item = db.GioHangItems.FirstOrDefault(x => x.GioHangId == cart.Id && x.MaBienThe == maBienThe);

                if (item == null)
                {
                    return Json(new { status = false });
                }

                item.SoLuong = soLuong;
                db.SaveChanges();
            }

            return Json(new { status = true });
        }

        public ActionResult ThanhToan()
        {
            if (Session["TaiKhoan"] == null)
                return RedirectToAction("DangNhap", "User");

            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;

            using (db)
            {
                var cart = db.GioHangs.FirstOrDefault(x => x.MaKhachHang == userId);

                var items = db.GioHangItems
                    .Where(x => x.GioHangId == cart.Id)
                    .Include("BienTheSanPham")
                    .Include("BienTheSanPham.SanPham")
                    .ToList();

                ViewBag.CartItems = items;
                ViewBag.TongTien = items.Sum(x => x.SoLuong * x.BienTheSanPham.GiaBan);

                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> ThanhToan(ThanhToanVM model)
        {
            if (Session["TaiKhoan"] == null)
                return RedirectToAction("DangNhap", "User");

            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;

            // Validate
            if (string.IsNullOrEmpty(model.TenNguoiNhan)
                || string.IsNullOrEmpty(model.DiaChiNhan)
                || string.IsNullOrEmpty(model.SoDienThoai))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin đặt hàng!";
                return RedirectToAction("ThanhToan");
            }

            var cart = db.GioHangs.FirstOrDefault(x => x.MaKhachHang == userId);
            var items = db.GioHangItems
                .Where(x => x.GioHangId == cart.Id)
                .Include("BienTheSanPham")
                .Include("BienTheSanPham.SanPham")
                .ToList();

            decimal tongTien = items.Sum(x => x.SoLuong * x.BienTheSanPham.GiaBan);

            // Nếu thanh toán VNPay → chưa tạo đơn, chuyển sang VNPay
            if (model.PhuongThucThanhToan == "VNPAY")
            {
                var maDonHang = TaoDonHang(db, items, model, userId, tongTien);

                return RedirectToAction("PaymentVNPAY", new { id = maDonHang });
            }

            // Nếu thanh toán COD → tạo đơn ngay
            int maDonHangVuaTao = TaoDonHang(db, items, model, userId, tongTien);

            await GuiMailDonHang(maDonHangVuaTao, kh.Email, model, tongTien, items);

            XoaGioHang(db, items);

            return RedirectToAction("DonHangThanhCong", new { id = maDonHangVuaTao });
        }
        private void XoaGioHang(PerfumeEntities1 db, List<GioHangItem> items)
        {
            foreach (var item in items)
                db.GioHangItems.Remove(item);

            db.SaveChanges();
        }

        private async Task GuiMailDonHang(
            int maDonHang,
            string email,
            ThanhToanVM model,
            decimal tongTien,
            List<GioHangItem> items)
                {
                    string subject = $"Xác nhận đơn hàng #{maDonHang}";
                    string encodedSubject = "=?UTF-8?B?" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(subject)) + "?=";

                    string emailContent = $@"
                <h2>ĐẶT HÀNG THÀNH CÔNG</h2>
                ...
            ";

            await Perfume.Helpers.MailHelper.SendMailAsync(email, encodedSubject, emailContent);
        }


        private int TaoDonHang(PerfumeEntities1 db, List<GioHangItem> items, ThanhToanVM model, int userId, decimal tongTien)
        {
            var donHang = new DonHang
            {
                MaKhachHang = userId,
                NgayDatHang = DateTime.Now,
                TongTien = tongTien,
                TenNguoiNhanHang = model.TenNguoiNhan,
                SDTNhanHang = model.SoDienThoai,
                DiaChiGiaoHang = model.DiaChiNhan,
                PhuongThucThanhToan = model.PhuongThucThanhToan,
                TrangThai = "Chờ xác nhận",
                DaThanhToan = false
            };

            db.DonHangs.Add(donHang);
            db.SaveChanges();

            foreach (var item in items)
            {
                db.ChiTietDonHangs.Add(new ChiTietDonHang
                {
                    MaDonHang = donHang.MaDonHang,
                    MaBienThe = item.MaBienThe,
                    SoLuong = item.SoLuong,
                    Gia = item.BienTheSanPham.GiaBan
                });
            }

            db.SaveChanges();
            return donHang.MaDonHang;
        }

        public ActionResult DonHangThanhCong(int id)
        {
            var donHang = db.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            if (donHang == null)
                return HttpNotFound();
            return View(donHang);
        }
        public ActionResult LichSuDonHang()
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            int userId = kh.MaKhachHang;

            using (var db = new PerfumeEntities1())
            {
                var orders = db.DonHangs
                    .Where(x => x.MaKhachHang == userId)
                    .OrderByDescending(x => x.NgayDatHang)
                    .ToList();

                return View(orders);
            }
        }
        public ActionResult ChiTietDonHang(int id)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
                return RedirectToAction("DangNhap", "User");

            using (var db = new PerfumeEntities1())
            {
                var order = db.DonHangs
                    .Include("ChiTietDonHangs")
                    .Include("ChiTietDonHangs.BienTheSanPham")
                    .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                    .FirstOrDefault(x => x.MaDonHang == id);

                if (order == null)
                {
                    return HttpNotFound();
                }

                if (order.MaKhachHang != kh.MaKhachHang)
                {
                    return RedirectToAction("LichSuDonHang", "User");
                }

                return View(order);
            }
        }

        public ActionResult PaymentVNPAY(int? id)
        {
            var donHang = db.DonHangs.Include(d => d.ChiTietDonHangs)
                    .FirstOrDefault(d => d.MaDonHang == id);
            if (donHang == null) return RedirectToAction("GioHang");

            string url = ConfigurationManager.AppSettings["Url"];
            string returnUrl = ConfigurationManager.AppSettings["ReturnUrl"];
            string tmnCode = ConfigurationManager.AppSettings["TmnCode"];
            string hashSecret = ConfigurationManager.AppSettings["HashSecret"];

            PayLib pay = new PayLib();

            var amount = db.ChiTietDonHangs 
                .Where(c => c.MaDonHang == donHang.MaDonHang)
                .Sum(c => (double?)(c.SoLuong * c.Gia)) ?? 0;

            pay.AddRequestData("vnp_Version", "2.1.0");
            pay.AddRequestData("vnp_Command", "pay");
            pay.AddRequestData("vnp_TmnCode", tmnCode);
            pay.AddRequestData("vnp_Amount", ((long)amount * 100).ToString());
            pay.AddRequestData("vnp_BankCode", "NCB");
            pay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            pay.AddRequestData("vnp_CurrCode", "VND");
            pay.AddRequestData("vnp_IpAddr", Util.GetIpAddress());
            pay.AddRequestData("vnp_Locale", "vn");
            pay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang " + donHang.MaDonHang);
            pay.AddRequestData("vnp_OrderType", "other");
            pay.AddRequestData("vnp_ReturnUrl", returnUrl);
            pay.AddRequestData("vnp_TxnRef", donHang.MaDonHang.ToString());

            string paymentUrl = pay.CreateRequestUrl(url, hashSecret);

            return Redirect(paymentUrl);
        }

        public async Task<ActionResult> PaymentConfirm()
        {
            var vnpayData = Request.QueryString;

            if (vnpayData.Count == 0)
            {
                ViewBag.Message = "Không nhận được phản hồi từ VNPay!";
                return View();
            }

            string hashSecret = ConfigurationManager.AppSettings["HashSecret"];
            PayLib pay = new PayLib();

            foreach (string key in vnpayData)
            {
                // Chỉ lấy các key bắt đầu vnp_
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    pay.AddResponseData(key, vnpayData[key]);
                }
            }

            string vnp_SecureHash = vnpayData["vnp_SecureHash"];
            long orderId = Convert.ToInt64(pay.GetResponseData("vnp_TxnRef"));
            string vnp_ResponseCode = pay.GetResponseData("vnp_ResponseCode");

            // Kiểm tra chữ ký
            bool checkSignature = pay.ValidateSignature(vnp_SecureHash, hashSecret);

            if (!checkSignature)
            {
                ViewBag.Message = "❌ Lỗi xác thực chữ ký VNPay!";
                return View();
            }

            using (var db = new PerfumeEntities1())
            {
                var donHang = db.DonHangs.FirstOrDefault(d => d.MaDonHang == orderId);

                if (donHang == null)
                {
                    ViewBag.Message = "Không tìm thấy đơn hàng.";
                    return View();
                }

                // Thành công: vnp_ResponseCode == "00"
                if (vnp_ResponseCode == "00")
                {
                    donHang.DaThanhToan = true;
                    donHang.TrangThai = "Đã thanh toán";
                    donHang.PhuongThucThanhToan = "VNPay";

                    db.SaveChanges();

                    // Xóa giỏ hàng theo khách
                    var cart = db.GioHangs.FirstOrDefault(g => g.MaKhachHang == donHang.MaKhachHang);

                    if (cart != null)
                    {
                        var items = db.GioHangItems.Where(i => i.GioHangId == cart.Id).ToList();
                        foreach (var it in items)
                            db.GioHangItems.Remove(it);


                        db.GioHangs.Remove(cart);
                        db.SaveChanges();
                    }

                    // Tạo nội dung mail
                    string emailContent = $@"
                <h2>Thanh toán thành công!</h2>
                <p>Đơn hàng <b>#{donHang.MaDonHang}</b> đã thanh toán thành công qua VNPay.</p>
                <p>Cảm ơn bạn đã mua hàng!</p>
                <p>Trạng thái đơn hàng hiện tại: <b>{donHang.TrangThai}</b></p>
                <hr>
                <a href='https://localhost:44305/GioHang/DonHangThanhCong/{donHang.MaDonHang}'
                   style='color: #0275d8'>
                    Xem chi tiết đơn hàng tại đây
                </a>";
                    emailContent += "<h3>Sản phẩm đã đặt:</h3>";
                    emailContent += "<table border='1' cellpadding='6'><tr><th>Tên</th><th>SL</th><th>Giá</th></tr>";

                    var listItems = db.ChiTietDonHangs
                                       .Where(x => x.MaDonHang == donHang.MaDonHang)
                                       .Include(x => x.BienTheSanPham.SanPham)
                                       .ToList();

                    foreach (var it in listItems)
                    {
                        emailContent += $@"
                        <tr>
                        <td>{it.BienTheSanPham.SanPham.TenSanPham}</td>
                        <td>{it.SoLuong}</td>
                        <td>{it.Gia.ToString("N0")} đ</td>
                        </tr>";
                                            }

                    emailContent += "</table>";

                    var kh = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == donHang.MaKhachHang);
                    string subject = $"Xác nhận đơn hàng #{donHang.MaDonHang}";
                    string encodedSubject = "=?UTF-8?B?" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(subject)) + "?=";
                    // Gửi email nếu có email khách
                    if (kh != null && !string.IsNullOrEmpty(kh.Email))
                    {
                        await Perfume.Helpers.MailHelper.SendMailAsync(
                            kh.Email,
                            encodedSubject,
                            emailContent
                        );
                    }

                    ViewBag.Message = "✔ Thanh toán thành công!";
                }
                else
                {
                    ViewBag.Message = "❌ Thanh toán thất bại. Mã lỗi: " + vnp_ResponseCode;
                }
            }

            return View();
        }

        [HttpPost]
        public ActionResult DanhGia(int maSanPham, int sao, string binhLuan)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
            {
                return Json(new { success = false, message = "login_required" });
            }

            int maKH = kh.MaKhachHang;

            // KIỂM TRA KHÁCH ĐÃ MUA VÀ HOÀN THÀNH ĐƠN
            var daMua = db.ChiTietDonHangs
                .Any(x =>
                    x.DonHang.MaKhachHang == maKH &&
                    x.BienTheSanPham.MaSanPham == maSanPham &&
                    x.DonHang.TrangThai == "Hoàn thành"
                );

            if (!daMua)
            {
                return Json(new { success = false, message = "not_purchased" });
            }

            // LƯU ĐÁNH GIÁ
            var newRate = new DanhGia
            {
                MaKhachHang = maKH,
                MaSanPham = maSanPham,
                Sao = sao,
                BinhLuan = binhLuan,
                NgayDanhGia = DateTime.Now,
                TrangThaiDuyet = true
            };

            db.DanhGias.Add(newRate);
            db.SaveChanges();

            // Cập nhật lại danh sách
            var danhGia = db.DanhGias
                .Where(x => x.MaSanPham == maSanPham)
                .ToList();

            double avg = danhGia.Any() ? danhGia.Average(x => x.Sao) ?? 0 : 0;

            return Json(new
            {
                success = true,
                avg,
                total = danhGia.Count
            });
        }

    }
}