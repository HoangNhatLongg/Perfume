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
            List<MENU> lst =db.MENUs.Where(m => m.ParentId == null).ToList();
            int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List<MENU> l = db.MENUs.Where(m => m.ParentId == id).ToList();

                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;

            return PartialView(lst);
        }
        [ChildActionOnly]
        public ActionResult LoadChildMenu(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = db.MENUs.Where(m => m.ParentId == parentId).OrderBy(m => m.OrderNumber).ToList();
            ViewBag.Count = lst.Count();
            int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List<MENU> l = db.MENUs.Where(m => m.ParentId == id).ToList();
                int k = l.Count();
                a[i] = k;

            }
            ViewBag.lst = a;
            return PartialView("LoadChildMenu", lst);
        }

        public ActionResult BannerPartial()
        {
            return PartialView();
        }

        public ActionResult Banner1()
        {
            var banner = db.Banners.FirstOrDefault(x => x.IsActive ==true && x.Position == 1);
            return PartialView(banner);
        }

        public ActionResult Banner2()
        {
            var banner = db.Banners.FirstOrDefault(x => x.IsActive == true && x.Position == 2);
            return PartialView(banner);
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }
    }
}