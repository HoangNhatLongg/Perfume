using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;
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
            if (Session["TaiKhoan"] != null)
            {
                return RedirectToAction("Index", "TrangChu");
            }

            HttpCookie cookie = Request.Cookies["DangNhap"];
            if (cookie != null)
            {
                string TenDN = cookie["TenDN"];

                var kh = db.KhachHangs.SingleOrDefault(x => x.TaiKhoan == TenDN);
                if (kh != null)
                {
                    Session["TaiKhoan"] = kh;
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
            Session["UserId"] = kh.MaKhachHang;
            Session["TenKhachHang"] = kh.HoTen;
            Session["Email"] = kh.Email;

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

        private string clientId = "626244207176-q1oim6bj6avv5aj2s8fv3icjorc86bo1.apps.googleusercontent.com";
        private string clientSecret = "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";
        private string redirectUri = "http://www.PerfumeStore.somee.com/User/LoginGoogle";

        public ActionResult GoogleLoginRedirect()
        {
            string url =
                "https://accounts.google.com/o/oauth2/v2/auth" +
                "?response_type=code" +
                "&scope=email%20profile" +
                "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri) +
                "&client_id=" + clientId;

            return Redirect(url);
        }

        private async Task<string> ExchangeCodeForTokenAsync(string code, string clientId, string redirectUri, string clientSecret)
        {
            string tokenEndpoint = "https://oauth2.googleapis.com/token";

            using (var client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new[]
                {
            new KeyValuePair<string, string>("code", code),
            new KeyValuePair<string, string>("client_id", clientId),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("redirect_uri", redirectUri),
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
        });

                var response = await client.PostAsync(tokenEndpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(responseString);

                if (json.error != null)
                {
                    throw new Exception("Error exchanging code: " + json.error_description);
                }

                return json.access_token;
            }
        }

        private async Task<dynamic> GetGoogleUserInfoAsync(string accessToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetAsync("https://www.googleapis.com/oauth2/v2/userinfo");
                var json = await response.Content.ReadAsStringAsync();

                return Newtonsoft.Json.JsonConvert.DeserializeObject(json);
            }
        }

        public async Task<ActionResult> LoginGoogle(string code)
        {
            string clientId = "626244207176-q1oim6bj6avv5aj2s8fv3icjorc86bo1.apps.googleusercontent.com";
            string clientSecret = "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";
            string redirectUri = "http://www.PerfumeStore.somee.com/User/LoginGoogle";

            if (string.IsNullOrEmpty(code))
                return RedirectToAction("DangNhap");

            try
            {
                var accessToken = await ExchangeCodeForTokenAsync(code, clientId, redirectUri, clientSecret);

                // Lấy thông tin user từ Google
                var userInfo = await GetGoogleUserInfoAsync(accessToken);

                string name = userInfo.name;
                string email = userInfo.email;

                if (string.IsNullOrEmpty(email))
                {
                    ViewBag.Error = "Không thể lấy email từ Google!";
                    return RedirectToAction("DangNhap");
                }

                // Kiểm tra xem email đã tồn tại chưa
                KhachHang kh = db.KhachHangs.SingleOrDefault(x => x.Email == email);

                if (kh == null)
                {
                    string pass = Guid.NewGuid().ToString("N").Substring(0, 10);

                    KhachHang khNew = new KhachHang
                    {
                        HoTen = name,
                        Email = email,
                        TaiKhoan = email.Length > 15 ? email.Substring(0, 15) : email,
                        MatKhau = pass
                    };

                    db.KhachHangs.Add(khNew);
                    db.SaveChanges();

                    Session["TaiKhoan"] = khNew;
                }
                else
                {
                    Session["TaiKhoan"] = kh;
                }


                return RedirectToAction("Index", "TrangChu");
            }
            catch (Exception ex)
            {
                return Content("Lỗi Google Login: " + ex.Message);
            }
        }
    }
}