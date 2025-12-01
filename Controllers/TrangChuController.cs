using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Controllers
{
    public class TrangChuController : Controller
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        // GET: TrangChu
        public ActionResult Index()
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
        public ActionResult Navpartial()
        {
            return PartialView();
        }

        public ActionResult BannerPartial()
        {
            return PartialView();
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }
    }
}