using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class Admin_HomeController : Controller
    {
        // GET: Perfume_Admin/Admin_Home
        PerfumeEntities1 db = new PerfumeEntities1();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(FormCollection f)
        {
            var sTenDN = f["username"];
            var sMatKhau = f["password"];
            var ad = db.ADMINs.SingleOrDefault(n => n.TenDN == sTenDN && n.MatKhau == sMatKhau);

            if(ad != null)
            {
                Session["Admin"] = ad;
                return RedirectToAction("Index", "QlSanPham");
            }
            else
            {
                ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }
        }
        [HttpGet]
        public ActionResult LogOut()
        {
            Session["Admin"] = null;
            return RedirectToAction("Login", "Admin_Home");
        }
    }
}