using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPM_Web_BanHang.Controllers
{
    public class ThongKeController : Controller
    {
        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");

        // GET: ThongKe/DoanhThuNam
        public ActionResult DoanhThuNam(int? nam)
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");

            int year = nam ?? DateTime.Now.Year;

            // Lấy doanh thu theo tháng (chỉ tháng có dữ liệu)
            var rawData = (from t in db.ThanhTiens
                           join c in db.CTHDs on t.MaHD equals c.MaHD
                           where c.NgayDat.Value.Year == year
                           group t by c.NgayDat.Value.Month into g
                           select new
                           {
                               Thang = g.Key,
                               DoanhThu = g.Sum(x => x.TongThanhTien)
                           }).ToList();

            // TẠO ĐỦ 12 THÁNG
            var labels = new List<string>();
            var values = new List<decimal>();

            for (int thang = 1; thang <= 12; thang++)
            {
                labels.Add("Tháng " + thang);

                var item = rawData.FirstOrDefault(x => x.Thang == thang);
                values.Add(item != null ? item.DoanhThu.Value : 0);
            }

            ViewBag.Nam = year;
            ViewBag.Labels = labels;
            ViewBag.Values = values;
            ViewBag.TongNam = values.Sum();

            return View();
        }
        public ActionResult TopSanPham(int? nam)
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");

            int year = nam ?? DateTime.Now.Year;

            var data = (from ct in db.CTHDs
                        join sp in db.SanPhams on ct.MaSP equals sp.MaSP
                        where ct.NgayDat.Value.Year == year
                        group ct by sp.TenSP into g
                        orderby g.Sum(x => x.SoLuong) descending
                        select new TopSanPhamViewModel
                        {
                            TenSP = g.Key,
                            TongSoLuong = g.Sum(x => x.SoLuong.Value),
                            DoanhThu = g.Sum(x => x.ThanhTien.Value)
                        }).Take(5).ToList();

            ViewBag.Nam = year;
            ViewBag.Labels = data.Select(x => x.TenSP).ToArray();
            ViewBag.Values = data.Select(x => x.TongSoLuong).ToArray();

            return View(data);
        }

    }
}