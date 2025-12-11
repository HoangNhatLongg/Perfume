using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Controllers
{
    public class YeuThichController : Controller
    {
        // GET: YeuThich
        PerfumeEntities1 db = new PerfumeEntities1();
        public ActionResult SanPhamYeuThich()
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            int maKH = kh.MaKhachHang;

            var list = db.YeuThiches
                .Where(x => x.MaKhachHang == maKH)
                .Select(x => new SanPhamVM
                {
                    SanPham = x.SanPham,
                    BienThe = x.SanPham.BienTheSanPhams.FirstOrDefault(),
                    SoDanhGia = x.SanPham.DanhGias.Count(),
                    DiemTrungBinh = x.SanPham.DanhGias.Average(d => (double?)d.Sao) ?? 0
                }).ToList();

            return View(list);
        }

        [HttpPost]
        public ActionResult Add(int id)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
            {
                return Json(new { success = false, message = "login_required" });
            }

            int maKh = kh.MaKhachHang;
            var item = db.YeuThiches.FirstOrDefault(x => x.MaKhachHang == maKh && x.MaSanPham == id);

            if (item != null)
            {
                db.YeuThiches.Remove(item);
                db.SaveChanges();
                return Json(new { success = true, liked = false });
            }

            db.YeuThiches.Add(new YeuThich
            {
                MaKhachHang = maKh,
                MaSanPham = id,
                NgayThem = DateTime.Now,
            });
            db.SaveChanges();

            return Json(new { success = true, liked = true });
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if(kh == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            int maKh = kh.MaKhachHang;
            var item = db.YeuThiches.FirstOrDefault(x => x.MaKhachHang == maKh && x.MaSanPham == id);

            if(item != null)
            {
                db.YeuThiches.Remove(item);
                db.SaveChanges();
            }
            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult Toggle(int id)
        {
            var kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
            {
                return Json(new { success = true, message = "login_required" });               
            }
            int maKh = kh.MaKhachHang;
            var item = db.YeuThiches.FirstOrDefault(x => x.MaKhachHang == maKh && x.MaSanPham == id);

            if(item != null)
            {
                db.YeuThiches.Remove(item);
                db.SaveChanges();

                return Json(new {  success = true, liked = false }); 
            }

            db.YeuThiches.Add(new YeuThich
            {
                MaKhachHang = maKh,
                MaSanPham = id,
                NgayThem = DateTime.Now,
            });
            db.SaveChanges();

            return Json(new { success = true, liked = true });
        }
    }
}