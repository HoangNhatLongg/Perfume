using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Controllers
{
    public class SanPhamController : Controller
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        // GET: SanPham
        public ActionResult DanhSachSanPham()
        {
            var sanPhams = db.SanPhams
            .Where(x => x.TrangThai == true && x.BienTheSanPhams.Any())
            .Select(x => new SanPhamVM
            {
                SanPham = x,
                BienThe = x.BienTheSanPhams.OrderBy(bt => bt.GiaBan).FirstOrDefault(),
                SoDanhGia = x.DanhGias.Count(),
                DiemTrungBinh = x.DanhGias.Average(d => (double?)d.Sao) ?? 0
            })
            .ToList();

            return View(sanPhams);
        }

        public ActionResult NhomHuongPartial()
        {

            var NhomHuong = db.NhomHuongs.ToList();
            return PartialView("_NhomHuongPartial", NhomHuong);
        }

        public ActionResult SanPhamTheoNhomHuong(int id)
        {
            var NhomHuong = db.NhomHuongs.FirstOrDefault(x => x.MaNhomHuong == id);

            var SanPhams = db.SanPhams.Where(x => x.MaNhomHuong == id).ToList();
            ViewBag.NhomHuong = NhomHuong.TenNhomHuong;

            return View(SanPhams);
        }
    }
}