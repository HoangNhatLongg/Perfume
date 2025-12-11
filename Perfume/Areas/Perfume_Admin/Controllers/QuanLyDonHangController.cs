using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class QuanLyDonHangController : BaseAdminController
    {
        // GET: Perfume_Admin/QuanLyDonHang
        PerfumeEntities1 db = new PerfumeEntities1();
        public ActionResult Index()
        {
            var list = db.DonHangs.OrderByDescending(x => x.NgayDatHang).ToList();
            return View(list);
        }
        public ActionResult XemChiTiet(int id)
        {
            var don = db.DonHangs
                .Include("ChiTietDonHangs")
                .Include("ChiTietDonHangs.BienTheSanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .FirstOrDefault(x => x.MaDonHang == id);

            if (don == null)
            {
                return HttpNotFound();
            }
            return View(don);
        }

        public ActionResult HuyDonHang(int id)
        {
            var don = db.DonHangs.FirstOrDefault(m => m.MaDonHang == id);
            if(don == null)
            {
                return HttpNotFound();
            }
            don.TrangThai = "Đã hủy";
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult CapNhatTrangThai(int id, string trangThai)
        {
            var don = db.DonHangs.SingleOrDefault(x => x.MaDonHang == id);

            if (don == null)
            {
                return Json(new { status = false });
            }

            don.TrangThai = trangThai;
            db.SaveChanges();

            return Json(new { status = true });
        }
    }
}