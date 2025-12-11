using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Perfume.Areas.Perfume_Admin.Controllers
{
    public class ThongKeController : BaseAdminController
    {
        // GET: Perfume_Admin/ThongKe
        PerfumeEntities1 db = new PerfumeEntities1();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DoanhThuNgay(string ngay)
        {
            DateTime selectedDate;

            if (!string.IsNullOrEmpty(ngay))
            {
                selectedDate = DateTime.Parse(ngay);
            }
            else
            {
                selectedDate = DateTime.Today;
            }

            var start = selectedDate.Date;                // 00:00
            var end = selectedDate.Date.AddDays(1);       // 23:59

            var doanhThu = db.DonHangs
                .Where(x =>
                    (
                        x.DaThanhToan == true ||
                        (x.PhuongThucThanhToan == "COD" && x.TrangThai == "Hoàn thành")
                    )
                    && x.NgayDatHang >= start
                    && x.NgayDatHang < end
                )
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            return Json(doanhThu, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DoanhThuThang(int? thang, int? nam)
        {
            int m = thang ?? DateTime.Now.Month;
            int y = nam ?? DateTime.Now.Year;

            var doanhThu = db.DonHangs
                .Where(x =>
                    (
                        x.DaThanhToan == true ||
                        (x.PhuongThucThanhToan == "COD" && x.TrangThai == "Hoàn thành")
                    )
                    && x.NgayDatHang.Value.Month == m
                    && x.NgayDatHang.Value.Year == y
                )
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            return Json(doanhThu, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DoanhThuNam(int? nam)
        {
            int y = nam ?? DateTime.Now.Year;

            var doanhThu = db.DonHangs
                .Where(x =>
                    (
                        x.DaThanhToan == true ||
                        (x.PhuongThucThanhToan == "COD" && x.TrangThai == "Hoàn thành")
                    )
                    && x.NgayDatHang.Value.Year == y
                )
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            return Json(doanhThu, JsonRequestBehavior.AllowGet);
        }

        // Lấy doanh thu 7 ngày gần nhất để vẽ biểu đồ
        public ActionResult Chart7Days()
        {
            DateTime today = DateTime.Today;

            var labels = new List<string>();
            var data = new List<decimal>();

            for (int i = 6; i >= 0; i--)
            {
                var day = today.AddDays(-i);
                var start = day.Date;
                var end = day.Date.AddDays(1);

                labels.Add(day.ToString("dd/MM"));

                var doanhThu = db.DonHangs
                    .Where(x =>
                        (
                            x.DaThanhToan == true ||
                            (x.PhuongThucThanhToan == "COD" && x.TrangThai == "Hoàn thành")
                        )
                        && x.NgayDatHang >= start
                        && x.NgayDatHang < end
                    )
                    .Sum(x => (decimal?)x.TongTien) ?? 0;

                data.Add(doanhThu);
            }

            return Json(new { labels, data }, JsonRequestBehavior.AllowGet);
        }
    }
}