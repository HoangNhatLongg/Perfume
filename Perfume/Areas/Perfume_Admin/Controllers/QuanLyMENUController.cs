using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class QuanLyMENUController : BaseAdminController
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        // GET: Perfume_Admin/QuanLyMENU
        public ActionResult Index()
        {
            return View();
        }

        // ====================== LẤY DANH SÁCH ======================
        public JsonResult DsMenu()
        {
            var ds = db.MENUs
                .OrderBy(m => m.OrderNumber)
                .Select(m => new {
                    m.Id,
                    m.MenuName,
                    m.MenuLink,
                    m.OrderNumber,
                    ParentName = m.ParentId == null ? "" :
                        db.MENUs.Where(x => x.Id == m.ParentId).Select(x => x.MenuName).FirstOrDefault()
                })
                .ToList();

            return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
        }

        // ====================== LẤY MENU CHA ======================
        public JsonResult DsParent()
        {
            var ds = db.MENUs
                .OrderBy(m => m.OrderNumber)
                .Select(m => new {
                    m.Id,
                    m.MenuName
                }).ToList();

            return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
        }

        // ====================== LẤY CHI TIẾT ======================
        public JsonResult Detail(int id)
        {
            var m = db.MENUs.Find(id);
            if (m == null)
                return Json(new { code = 404, msg = "Không tìm thấy menu" }, JsonRequestBehavior.AllowGet);

            return Json(new
            {
                code = 200,
                menu = new
                {
                    m.Id,
                    m.MenuName,
                    m.MenuLink,
                    m.OrderNumber,
                    m.ParentId
                }
            }, JsonRequestBehavior.AllowGet);
        }

        // ====================== THÊM ======================
        [HttpPost]
        public JsonResult Add(string name, string link, int? parentId, int orderNumber)
        {
            try
            {
                MENU m = new MENU()
                {
                    MenuName = name,
                    MenuLink = string.IsNullOrEmpty(link) ? "#" : link,
                    ParentId = parentId == 0 ? null : parentId,
                    OrderNumber = orderNumber
                };

                db.MENUs.Add(m);
                db.SaveChanges();
                return Json(new { code = 200, msg = "Thêm menu thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ====================== CẬP NHẬT ======================
        [HttpPost]
        public JsonResult Update(int id, string name, string link, int? parentId, int orderNumber)
        {
            try
            {
                var m = db.MENUs.Find(id);
                if (m == null)
                    return Json(new { code = 404, msg = "Không tìm thấy menu!" });

                m.MenuName = name;
                m.MenuLink = string.IsNullOrEmpty(link) ? "#" : link;
                m.OrderNumber = orderNumber;
                m.ParentId = parentId == 0 ? null : parentId;

                db.SaveChanges();
                return Json(new { code = 200, msg = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ====================== XÓA ======================
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                bool hasChildren = db.MENUs.Any(n => n.ParentId == id);
                if (hasChildren)
                    return Json(new { code = 400, msg = "Không thể xóa vì có menu con!" });

                var m = db.MENUs.Find(id);
                if (m == null)
                    return Json(new { code = 404, msg = "Không tìm thấy menu!" });

                db.MENUs.Remove(m);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
    }
}