using Perfume.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class QuanLyBannerController : BaseAdminController
    {
        // GET: Perfume_Admin/QuanLyBanner
        PerfumeEntities1 db = new PerfumeEntities1();

        public ActionResult Index()
        {
            var banners = db.Banners.OrderBy(x => x.Position).ToList();
            return View(banners);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Banner model, HttpPostedFileBase ImageBanner)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(model);
            }

            if (ImageBanner != null && ImageBanner.ContentLength > 0)
            {
                string fileName = DateTime.Now.Ticks + Path.GetExtension(ImageBanner.FileName);
                string path = Path.Combine(Server.MapPath("~/Images/Banner/"), fileName);

                ImageBanner.SaveAs(path);
                model.ImageBanner = "/Images/Banner/" + fileName;
            }

            model.NgayTao = DateTime.Now;

            db.Banners.Add(model);
            db.SaveChanges();

            TempData["Success"] = "Thêm banner thành công!";
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            var banner = db.Banners.Find(id);
            return View(banner);
        }

        [HttpPost]
        public ActionResult Edit(Banner model)
        {
            var banner = db.Banners.Find(model.Id);
            if (banner == null) return HttpNotFound();

            banner.Title = model.Title;
            banner.Subtitle = model.Subtitle;
            banner.IsActive = model.IsActive;
            banner.Position = model.Position;

            if (!string.IsNullOrEmpty(model.ImageBanner))
                banner.ImageBanner = model.ImageBanner;

            db.SaveChanges();

            TempData["Success"] = "Cập nhật banner thành công!";
            return RedirectToAction("Index");
        }
    }
}