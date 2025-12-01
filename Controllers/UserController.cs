using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Perfume.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        PerfumeEntities1 db = new PerfumeEntities1();
        [HttpGet]
        public ActionResult DangNhap()
        {
            HttpCookie cookie = Request.Cookies["DangNhap"];
            if (cookie != null)
            {
                string TenDN = cookie["TenDN"];

                var kh = db.KhachHangs.SingleOrDefault(x => x.TaiKhoan == TenDN);
                if (kh != null)
                {
                    Session["TaiKhoan"] = kh;
                    return RedirectToAction("Index", "TrangChu");
                }
            }
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(DangNhapVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string passwordHashed = MaHoa.ToSHA256(model.MatKhau);

            var kh = db.KhachHangs
                .SingleOrDefault(x => x.TaiKhoan == model.TenDN && x.MatKhau == passwordHashed);

            if (kh == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            Session["TaiKhoan"] = kh;

            if (model.GhiNho)
            {
                HttpCookie cookie = new HttpCookie("DangNhap");
                cookie["TenDN"] = model.TenDN;
                cookie.Expires = DateTime.Now.AddDays(7); 
                Response.Cookies.Add(cookie);
            }
            else
            {
                if (Request.Cookies["DangNhap"] != null)
                {
                    Response.Cookies["DangNhap"].Expires = DateTime.Now.AddDays(-1);
                }
            }

            return RedirectToAction("Index", "TrangChu");
        }

        public ActionResult DangXuat()
        {
            Session["TaiKhoan"] = null;

            if (Request.Cookies["DangNhap"] != null)
            {
                Response.Cookies["DangNhap"].Expires = DateTime.Now.AddDays(-1);
            }

            return RedirectToAction("DangNhap");
        }
        [HttpGet]
        public ActionResult DangKy()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult DangKy(KhachHangVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (db.KhachHangs.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng.");
                return View(model);
            }
            if (db.KhachHangs.Any(x => x.TaiKhoan == model.TenDN))
            {
                ModelState.AddModelError("TenDN", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            KhachHang kh = new KhachHang
            {
                HoTen = model.HoTen,
                Email = model.Email,
                TaiKhoan = model.TenDN,
                MatKhau = MaHoa.ToSHA256(model.MatKhau),
                NgayTao = DateTime.Now
            };

            db.KhachHangs.Add(kh);
            db.SaveChanges();

            GuiEmailThongBao(kh.Email, kh.HoTen);
            TempData["ThongBao"] = "Đăng ký thành công!";
            return RedirectToAction("DangNhap");
        }

        public void GuiEmailThongBao(string email, string tenKH)
        {
            var fromEmail = "2324802010276@student.tdmu.edu.vn";
            var pass = "ogcl rtbz qgro xldd";

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail, "Helios Perfume");
            message.To.Add(email);
            message.Subject = "Đăng ký tài khoản thành công";
            message.Body = $"Xin chào {tenKH},\n\n"
                         + "Tài khoản của bạn đã được tạo thành công.\n"
                         + $"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}\n\n"
                         + "Cảm ơn bạn đã đăng ký!";
            message.IsBodyHtml = false;

            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(fromEmail, pass)
            };

            smtp.Send(message);
        }
    }
}