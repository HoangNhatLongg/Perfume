using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;
using System.Web.UI;
using PagedList;

namespace Perfume.Controllers
{
    public class SanPhamController : Controller
    {
        PerfumeEntities1 db = new PerfumeEntities1();
        // GET: SanPham
        public ActionResult DanhSachSanPham(int? page, string keyword, int? maDanhMuc, int? maNhomHuong, int? maHang)
        {
            int pageSize = 8;
            int pageNumber = page ?? 1;

            var query = db.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.TenSanPham.Contains(keyword));
            }
            if (maDanhMuc.HasValue && maDanhMuc > 0)
            {
                query = query.Where(x => x.MaDanhMuc == maDanhMuc);
            }

            if (maNhomHuong.HasValue && maNhomHuong > 0)
            {
                query = query.Where(x => x.MaNhomHuong == maNhomHuong);
            }

            if (maHang.HasValue && maHang > 0)
            {
                query = query.Where(x => x.MaHang == maHang);
            }

            var sanPhams = query
                .OrderByDescending(x => x.NgayTao) 
                .Select(x => new SanPhamVM
                {
                    SanPham = x,
                    BienThe = x.BienTheSanPhams.FirstOrDefault(),
                    SoDanhGia = x.DanhGias.Count(),
                    DiemTrungBinh = x.DanhGias.Average(d => (double?)d.Sao) ?? 0
                })
                .ToPagedList(pageNumber, pageSize);

            ViewBag.keyword = keyword;
            ViewBag.maDanhMuc = maDanhMuc;
            ViewBag.maNhomHuong = maNhomHuong;
            ViewBag.maHang = maHang;

            ViewBag.DanhMucList = new SelectList(db.DanhMucs, "MaDanhMuc", "TenDanhMuc", maDanhMuc);
            ViewBag.NhomHuongList = new SelectList(db.NhomHuongs, "MaNhomHuong", "TenNhomHuong", maNhomHuong);
            ViewBag.HangList = new SelectList(db.HangNuocHoas, "MaHang", "TenHang", maHang);

            return View(sanPhams);

        }
        public ActionResult DanhSachSanPhamPartial()
        {
            var sanPhams = db.SanPhams
            .Where(x => x.TrangThai == true && x.BienTheSanPhams.Any())
            .OrderByDescending(x=> x.NgayTao)
            .Select(x => new SanPhamVM
            {
                SanPham = x,
                BienThe = x.BienTheSanPhams.OrderBy(bt => bt.GiaBan).FirstOrDefault(),
                SoDanhGia = x.DanhGias.Count(),
                DiemTrungBinh = x.DanhGias.Average(d => (double?)d.Sao) ?? 0
            })
            .ToList();

            return PartialView(sanPhams);
        }
        public ActionResult SanPhamBanChay()
        {
            var result = db.ChiTietDonHangs
                .GroupBy(ct => ct.BienTheSanPham.MaSanPham)
                .Select(g => new
                {
                    MaSanPham = g.Key,
                    TongDaBan = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.TongDaBan)
                .Take(10)
                .Join(db.SanPhams,
                    t => t.MaSanPham,
                    sp => sp.MaSanPham,
                    (t, sp) => new SanPhamVM
                    {
                        SanPham = sp,
                        BienThe = sp.BienTheSanPhams.OrderBy(x => x.GiaBan).FirstOrDefault(),
                        SoDanhGia = sp.DanhGias.Count(),
                        DiemTrungBinh = sp.DanhGias.Average(z => (double?)z.Sao) ?? 0,
                        TongDaBan = t.TongDaBan
                    })
                .ToList();

            return View(result);
        }

        public ActionResult SanPhamBanChayPartial()
        {
            var result = db.ChiTietDonHangs
                .GroupBy(ct => ct.BienTheSanPham.MaSanPham)
                .Select(g => new
                {
                    MaSanPham = g.Key,
                    TongDaBan = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.TongDaBan)
                .Take(10)
                .Join(db.SanPhams,
                    t => t.MaSanPham,
                    sp => sp.MaSanPham,
                    (t, sp) => new SanPhamVM
                    {
                        SanPham = sp,
                        BienThe = sp.BienTheSanPhams.OrderBy(x => x.GiaBan).FirstOrDefault(),
                        SoDanhGia = sp.DanhGias.Count(),
                        DiemTrungBinh = sp.DanhGias.Average(z => (double?)z.Sao) ?? 0,
                        TongDaBan = t.TongDaBan
                    })
                .ToList();

            return PartialView(result);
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
            ViewBag.MoTa = NhomHuong.MoTa;

            return View(SanPhams);
        }
        public ActionResult SanPhamTheoDanhMuc(int id)
        {
            var danhmuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == id);
            var sanPhams = db.SanPhams.Where(x => x.MaNhomHuong == id);
            ViewBag.DanhMuc = danhmuc.TenDanhMuc + " " + danhmuc.MoTa;

            return View(sanPhams);
        }

        public ActionResult SanPhamTheoHang(int id)
        {
            var Hang = db.HangNuocHoas.FirstOrDefault(x => x.MaHang == id);
            var sanPhams = db.SanPhams.Where(x => x.MaHang == id);
            ViewBag.Hang = Hang.TenHang;
            ViewBag.MoTa = Hang.MoTa;

            return View(sanPhams);
        }
        public ActionResult ChiTietSanPham(int id)
        {

            using (var db = new PerfumeEntities1())
            {
                var sp = db.SanPhams
                    .Include("HangNuocHoa")
                    .Include("DanhMuc")
                    .Include("BienTheSanPhams")
                    .Include("NhomHuong1")
                    .Include("DanhGias.KhachHang") // quan trọng: load người đánh giá
                    .FirstOrDefault(x => x.MaSanPham == id);

                if (sp == null)
                    return HttpNotFound();

                var bienThe = sp.BienTheSanPhams.ToList();

                // Lấy danh sách đánh giá theo sản phẩm
                var list = sp.DanhGias.OrderByDescending(x => x.NgayDanhGia).ToList();

                ViewData["Star5"] = list.Count(x => x.Sao == 5);
                ViewData["Star4"] = list.Count(x => x.Sao == 4);
                ViewData["Star3"] = list.Count(x => x.Sao == 3);
                ViewData["Star2"] = list.Count(x => x.Sao == 2);
                ViewData["Star1"] = list.Count(x => x.Sao == 1);


                ViewBag.TotalRating = list.Count;
                ViewBag.AverageRating = list.Count > 0 ? list.Average(x => x.Sao) : 0;

                // Lưu danh sách đánh giá xuống view
                ViewBag.DanhGias = list;

                // Giá giả lập
                ViewBag.GiaGoc = bienThe.Any() ? bienThe.Min(x => x.GiaBan) + 200000 : 0;
                ViewBag.BienThe = bienThe;

                var kh = Session["TaiKhoan"] as KhachHang;
                bool isFavorite = false;

                if (kh != null)
                {
                    isFavorite = db.YeuThiches.Any(x =>
                        x.MaKhachHang == kh.MaKhachHang
                        && x.MaSanPham == sp.MaSanPham);
                }

                ViewBag.IsFavorite = isFavorite;

                return View(sp);
            }
        }
        
        public ActionResult SanPhamMuaThuDong()
        {
            // Danh sách các ID nhóm hương muốn lấy
            var idsMuaDong = new List<int?> { 7, 8, 11 };

            var model = db.SanPhams
                .Where(x => x.TrangThai == true
                            && x.MaNhomHuong != null
                            && idsMuaDong.Contains(x.MaNhomHuong))
                .Select(x => new SanPhamVM
                {
                    SanPham = x,
                    BienThe = x.BienTheSanPhams.OrderBy(bt => bt.GiaBan).FirstOrDefault(),
                    SoDanhGia = x.DanhGias.Count(),
                    DiemTrungBinh = x.DanhGias.Average(d => (double?)d.Sao) ?? 5
                })
                .OrderByDescending(x => x.SanPham.NgayTao)
                .ToList();


            return View(model);
        }

        [HttpPost]
        public ActionResult ThemDanhGia(int maSanPham, int sao, string binhLuan)
        {
            var kh = Session["TaiKhoan"] as KhachHang;

            if (kh == null)
            {
                return Json(new { success = false, message = "login_required" }, JsonRequestBehavior.AllowGet);
            }

            using (var db = new PerfumeEntities1())
            {
                bool daMua = db.ChiTietDonHangs.Any(x =>
                    x.DonHang.MaKhachHang == kh.MaKhachHang &&
                    x.BienTheSanPham.MaSanPham == maSanPham
                );

                if (!daMua)
                {
                    return Json(new { success = false, message = "not_purchased" }, JsonRequestBehavior.AllowGet);
                }

                var dg = new DanhGia
                {
                    MaSanPham = maSanPham,
                    MaKhachHang = kh.MaKhachHang,
                    Sao = sao,
                    BinhLuan = binhLuan,
                    NgayDanhGia = DateTime.Now,
                    TrangThaiDuyet = true
                };

                db.DanhGias.Add(dg);
                db.SaveChanges();

                var list = db.DanhGias.Where(x => x.MaSanPham == maSanPham).ToList();

                double avg = list.Count > 0 ? list.Average(x => (double)(x.Sao ?? 0)) : 0;


                int star1 = list.Count(x => x.Sao == 1);
                int star2 = list.Count(x => x.Sao == 2);
                int star3 = list.Count(x => x.Sao == 3);
                int star4 = list.Count(x => x.Sao == 4);
                int star5 = list.Count(x => x.Sao == 5);

                return Json(new
                {
                    success = true,
                    message = "done",
                    average = Math.Round(avg, 1),
                    total = list.Count,
                    star1,
                    star2,
                    star3,
                    star4,
                    star5
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}