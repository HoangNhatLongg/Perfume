using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class QuanLyKhachHangController : BaseAdminController
    {
        // GET: Perfume_Admin/QuanLyKhachHang
        PerfumeEntities1 db = new PerfumeEntities1();
        public ActionResult Index()
        {
            var kh = db.KhachHangs.OrderByDescending(n => n.NgayTao).ToList();
            return View(kh);
        }

        public ActionResult XoaTK(int id)
        {
            var kh = db.KhachHangs.SingleOrDefault(n => n.MaKhachHang == id);

            db.KhachHangs.Remove(kh);
            db.SaveChanges();
            return View(kh);
        }
    }
}