using Perfume.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class QlThongTinSPController : BaseAdminController
    {
        // GET: Perfume_Admin/QlThongTinSP
        PerfumeEntities1 db = new PerfumeEntities1();

        // ====================== HÃNG ============================
        public ActionResult Hang()
        {
            return View();
        }

        [HttpGet]
        public JsonResult DsHang()
        {
            var ds = db.HangNuocHoas
                .Select(x => new
                {
                    x.MaHang,
                    x.TenHang,
                    x.MoTa,
                    Logo = x.LogoURL
                })
                .ToList();

            return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
        }

        // ====================== CHI TIẾT HÃNG ============================
        [HttpGet]
        public JsonResult DetailHang(int id)
        {
            try
            {
                var h = db.HangNuocHoas.Find(id);
                if (h == null)
                    return Json(new { code = 404, msg = "Không tìm thấy hãng!" }, JsonRequestBehavior.AllowGet);

                return Json(new
                {
                    code = 200,
                    hang = new
                    {
                        h.MaHang,
                        h.TenHang,
                        h.MoTa,
                        h.LogoURL
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        // ======================= UPLOAD LOGO ==============================
        [HttpPost]
        public JsonResult UploadLogo(HttpPostedFileBase file)
        {
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string path = Server.MapPath("~/Images/Logo/" + fileName);

                    // Tạo thư mục nếu chưa có
                    var folder = Server.MapPath("~/Images/Logo/");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    file.SaveAs(path);

                    return Json(new { code = 200, link = "/Images/Logo/" + fileName });
                }

                return Json(new { code = 400, msg = "Không có file!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
       

        // ====================== THÊM HÃNG ============================
        [HttpPost]
        public JsonResult AddHang(string tenHang, string moTa, string logo)
        {
            try
            {
                HangNuocHoa h = new HangNuocHoa()
                {
                    TenHang = tenHang,
                    MoTa = moTa,
                    LogoURL = logo
                };

                db.HangNuocHoas.Add(h);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm hãng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ====================== CẬP NHẬT HÃNG ============================
        [HttpPost]
        public JsonResult UpdateHang(int id, string tenHang, string moTa, string logo)
        {
            try
            {
                var h = db.HangNuocHoas.Find(id);
                if (h == null)
                    return Json(new { code = 404, msg = "Không tìm thấy hãng!" });

                h.TenHang = tenHang;
                h.MoTa = moTa;
                if (!string.IsNullOrEmpty(logo))
                    h.LogoURL = logo;

                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật hãng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ====================== XÓA HÃNG ============================
        [HttpPost]
        public JsonResult DeleteHang(int id)
        {
            try
            {
                var hang = db.HangNuocHoas.Find(id);
                if (hang == null)
                    return Json(new { code = 404, msg = "Không tìm thấy hãng!" });

                db.HangNuocHoas.Remove(hang);

                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        code = 500,
                        msg = ex.InnerException?.InnerException?.Message ?? ex.Message
                    });
                }

                return Json(new { code = 200, msg = "Xóa hãng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ====================== DANH MỤC ============================
        public ActionResult DanhMuc()
        {
            return View(db.DanhMucs.ToList());
        }

        [HttpPost]
        public JsonResult AddDanhMuc(string ten, string moTa)
        {
            try
            {
                DanhMuc dm = new DanhMuc()
                {
                    TenDanhMuc = ten,
                    MoTa = moTa
                };
                db.DanhMucs.Add(dm);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm danh mục thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteDanhMuc(int id)
        {
            try
            {
                var dm = db.DanhMucs.Find(id);
                if (dm == null)
                    return Json(new { code = 404, msg = "Không tìm thấy danh mục!" });

                db.DanhMucs.Remove(dm);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Đã xóa danh mục và các sản phẩm liên quan!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.InnerException?.Message ?? ex.Message });
            }
        }
        public JsonResult DanhMucList()
        {
            var ds = db.DanhMucs.Select(x => new {
                x.MaDanhMuc,
                x.TenDanhMuc,
                x.MoTa
            }).ToList();

            return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DetailDanhMuc(int id)
        {
            var dm = db.DanhMucs.Find(id);

            return Json(new { code = 200, dm }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateDanhMuc(int id, string ten, string moTa)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null)
                return Json(new { code = 404, msg = "Không tìm thấy danh mục!" });

            dm.TenDanhMuc = ten;
            dm.MoTa = moTa;
            db.SaveChanges();

            return Json(new { code = 200, msg = "Cập nhật danh mục thành công!" });
        }


        // ====================== NHÓM HƯƠNG ============================
        public ActionResult NhomHuong()
        {
            return View(db.NhomHuongs.ToList());
        }

        [HttpPost]
        public JsonResult AddNhomHuong(string ten, string moTa, string anh)
        {
            try
            {
                NhomHuong nh = new NhomHuong()
                {
                    TenNhomHuong = ten,
                    MoTa = moTa,
                    Anh = anh
                };

                db.NhomHuongs.Add(nh);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm nhóm hương thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteNhomHuong(int id)
        {
            try
            {
                var nh = db.NhomHuongs.Find(id);
                if (nh == null)
                    return Json(new { code = 404, msg = "Không tìm thấy nhóm hương!" });

                db.NhomHuongs.Remove(nh);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa nhóm hương và sản phẩm liên quan thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.InnerException?.Message ?? ex.Message });
            }
        }
        public JsonResult NhomHuongList()
        {
            var ds = db.NhomHuongs.Select(x => new {
                x.MaNhomHuong,
                x.TenNhomHuong,
                x.MoTa,
                x.Anh
            }).ToList();

            return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult DetailNhomHuong(int id)
        {
            try
            {
                var nh = db.NhomHuongs.Find(id);
                if (nh == null)
                    return Json(new { code = 404, msg = "Không tìm thấy nhóm hương!" }, JsonRequestBehavior.AllowGet);

                return Json(new
                {
                    code = 200,
                    nh = new
                    {
                        nh.MaNhomHuong,
                        nh.TenNhomHuong,
                        nh.MoTa,
                        nh.Anh
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateNhomHuong(int id, string ten, string moTa, string anh)
        {
            var nh = db.NhomHuongs.Find(id);
            if (nh == null)
                return Json(new { code = 404, msg = "Không tìm thấy nhóm hương!" });

            nh.TenNhomHuong = ten;
            nh.MoTa = moTa;

            if (!string.IsNullOrEmpty(anh))
                nh.Anh = anh;

            db.SaveChanges();

            return Json(new { code = 200, msg = "Cập nhật nhóm hương thành công!" });
        }
        [HttpPost]
        public JsonResult UploadAnhNhomHuong()
        {
            try
            {
                if (Request.Files.Count == 0)
                    return Json(new { code = 400, msg = "Không có file" });

                var file = Request.Files[0];
                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                string path = Server.MapPath("~/Images/NhomHuong/" + fileName);
                file.SaveAs(path);

                return Json(new { code = 200, link = "/Images/NhomHuong/" + fileName });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

    }
}