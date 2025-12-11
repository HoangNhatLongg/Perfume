using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class BienTheSanPhamDTO
    {
        public int MaSanPham { get; set; }
        public int DungTich { get; set; }
        public string NongDo { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string AnhBienThe { get; set; }
    }
    public class QlSanPhamController : BaseAdminController
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        public ActionResult Index()
        {
            ViewBag.MaHang = new SelectList(db.HangNuocHoas.ToList(), "MaHang", "TenHang");
            ViewBag.MaDanhMuc = new SelectList(db.DanhMucs.ToList(), "MaDanhMuc", "TenDanhMuc");
            ViewBag.MaNhomHuong = new SelectList(db.NhomHuongs.ToList(), "MaNhomHuong", "TenNhomHuong");
            return View();
        }
        public JsonResult DsSanPham()
        {
            try
            {
                var ds = db.SanPhams
                    .Include(x => x.HangNuocHoa)
                    .Include(x => x.DanhMuc)
                    .Include(x => x.NhomHuong1)
                    .ToList()
                    .Select(x => new
                    {
                        x.MaSanPham,
                        x.TenSanPham,
                        TenHang = x.HangNuocHoa?.TenHang,
                        TenDanhMuc = x.DanhMuc?.TenDanhMuc,
                        TenNhomHuong = x.NhomHuong1?.TenNhomHuong,
                        x.Anh,
                        x.TrangThai
                    });

                return Json(new { code = 200, ds }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

            //UPLOAD ẢNH SẢN PHẨM
        [HttpPost]
        public JsonResult UploadImage(HttpPostedFileBase file)
        {
            try
            {
                if (file == null || file.ContentLength == 0)
                    return Json(new { code = 400, msg = "Không có file!" });

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string path = Server.MapPath("~/Images/SanPham/" + fileName);

                file.SaveAs(path);

                return Json(new { code = 200, link = "/Images/SanPham/" + fileName });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

            //UPLOAD ẢNH BIẾN THỂ
        [HttpPost]
        public JsonResult UploadVariantImage(HttpPostedFileBase file)
        {
            try
            {
                if (file == null || file.ContentLength == 0)
                    return Json(new { code = 400, msg = "Không có file!" });

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string path = Server.MapPath("~/Images/BienThe/" + fileName);

                file.SaveAs(path);

                return Json(new { code = 200, link = "/Images/BienThe/" + fileName });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

            //CHI TIẾT SẢN PHẨM
        public JsonResult Detail(int id)
        {
            try
            {
                var sp = db.SanPhams
                    .Include(s => s.BienTheSanPhams)
                    .FirstOrDefault(s => s.MaSanPham == id);

                if (sp == null)
                    return Json(new { code = 404, msg = "Không tìm thấy sản phẩm!" }, JsonRequestBehavior.AllowGet);

                var detail = new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MoTa,
                    sp.Anh,
                    sp.MaHang,
                    sp.MaDanhMuc,
                    sp.MaNhomHuong,
                    sp.DoLuuHuong,

                    BienThe = sp.BienTheSanPhams.Select(v => new
                    {
                        v.MaBienThe,
                        v.DungTich,
                        v.NongDo,
                        v.GiaBan,
                        v.SoLuongTon,
                        v.AnhBienThe
                    })
                };

                return Json(new { code = 200, sp = detail }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

            //THÊM SẢN PHẨM
        [HttpPost]
        public JsonResult Add(string tenSanPham, string moTa, string anh,
                              int? maHang, int? maDanhMuc, int? maNhomHuong, string doLuuHuong)
        {
            try
            {
                SanPham sp = new SanPham()
                {
                    TenSanPham = tenSanPham,
                    MoTa = moTa,
                    Anh = anh,
                    MaHang = maHang,
                    MaDanhMuc = maDanhMuc,
                    MaNhomHuong = maNhomHuong,
                    DoLuuHuong = doLuuHuong,
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };

                db.SanPhams.Add(sp);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Thêm sản phẩm thành công!", id = sp.MaSanPham });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

            //CẬP NHẬT SẢN PHẨM
        [HttpPost]
        public JsonResult Update(int id, string tenSanPham, string moTa, string anh,
                                 int? maHang, int? maDanhMuc, int? maNhomHuong, string doLuuHuong)
        {
            try
            {
                var sp = db.SanPhams.Find(id);
                if (sp == null)
                    return Json(new { code = 404, msg = "Không tìm thấy sản phẩm!" });

                sp.TenSanPham = tenSanPham;
                sp.MoTa = moTa;
                sp.Anh = anh;
                sp.MaHang = maHang;
                sp.MaDanhMuc = maDanhMuc;
                sp.MaNhomHuong = maNhomHuong;
                sp.DoLuuHuong = doLuuHuong;

                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Cập nhật sản phẩm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

            //XÓA SẢN PHẨM
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var sp = db.SanPhams.Find(id);
                if (sp == null)
                    return Json(new { code = 404, msg = "Không tìm thấy sản phẩm!" });

                db.SanPhams.Remove(sp);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Xóa sản phẩm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        /*==========================================================
            THÊM BIẾN THỂ 1 DÒNG
        ==========================================================*/
        [HttpPost]
        public JsonResult AddVariant(int maSanPham, int dungTich, string nongDo,
                                     decimal giaBan, int soLuongTon, string anhBienThe)
        {
            try
            {
                BienTheSanPham bt = new BienTheSanPham()
                {
                    MaSanPham = maSanPham,
                    DungTich = dungTich,
                    NongDo = nongDo,
                    GiaBan = giaBan,
                    SoLuongTon = soLuongTon,
                    AnhBienThe = anhBienThe,
                    NgayTao = DateTime.Now
                };

                db.BienTheSanPhams.Add(bt);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Thêm biến thể thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        /*==========================================================
            XÓA BIẾN THỂ
        ==========================================================*/
        [HttpPost]
        public JsonResult DeleteVariant(int maBienThe)
        {
            try
            {
                var bt = db.BienTheSanPhams.Find(maBienThe);
                if (bt == null)
                    return Json(new { code = 404, msg = "Không tìm thấy biến thể!" });

                db.BienTheSanPhams.Remove(bt);
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Xóa biến thể thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        /*==========================================================
            THÊM NHIỀU BIẾN THỂ (DÒNG)
        ==========================================================*/
        [HttpPost]
        public JsonResult AddVariantList(List<BienTheSanPhamDTO> list)
        {
            try
            {
                foreach (var v in list)
                {
                    BienTheSanPham bt = new BienTheSanPham()
                    {
                        MaSanPham = v.MaSanPham,
                        DungTich = v.DungTich,
                        NongDo = v.NongDo,
                        GiaBan = v.GiaBan,
                        SoLuongTon = v.SoLuongTon,
                        AnhBienThe = v.AnhBienThe,
                        NgayTao = DateTime.Now
                    };

                    db.BienTheSanPhams.Add(bt);
                }

                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return Json(new { code = 500, msg = ex.InnerException?.InnerException?.Message ?? ex.Message });
                }

                return Json(new { code = 200, msg = "Thêm danh sách biến thể thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
        [HttpPost]
        public JsonResult ToggleStatus(int id, bool status)
        {
            try
            {
                var sp = db.SanPhams.Find(id);
                if (sp == null)
                    return Json(new { code = 404, msg = "Không tìm thấy sản phẩm!" });

                sp.TrangThai = status;
                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật trạng thái thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
    }
}