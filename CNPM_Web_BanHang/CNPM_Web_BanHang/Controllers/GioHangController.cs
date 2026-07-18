using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPM_Web_BanHang.Controllers
{
    public class GioHangController : Controller
    {
        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");
        // GET: GioHang
        public ActionResult Index()
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];

            ViewBag.MaUser = maUser;

            return View();
        }

        public ActionResult ThemVaoGio(int maSP, int soLuong = 1)
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];

            // 2. Lấy giỏ hàng của user
            GioHang gh = db.GioHangs.FirstOrDefault(g => g.MaUser == maUser);

            if (gh == null)
            {
                gh = new GioHang
                {
                    MaUser = maUser,
                    GiaTriGioHang = 0
                };
                db.GioHangs.InsertOnSubmit(gh);
                db.SubmitChanges();
            }

            // 4. Kiểm tra sản phẩm trong CTGH
            CTGH chitiet = db.CTGHs.FirstOrDefault(c =>
                c.MaGioHang == gh.MaGioHang && c.MaSP == maSP);

            if (chitiet != null)
            {
                chitiet.SoLuong += soLuong;
            }
            else
            {
                chitiet = new CTGH
                {
                    MaGioHang = gh.MaGioHang,
                    MaSP = maSP,
                    SoLuong = soLuong
                };
                db.CTGHs.InsertOnSubmit(chitiet);
            }

            db.SubmitChanges();
            return RedirectToAction("XemGioHang");
        }



        public ActionResult XemGioHang()
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];

            var gh = db.GioHangs.FirstOrDefault(g => g.MaUser == maUser);
            if (gh == null)
                return View(new List<CTGH>());

            var data = db.CTGHs.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
            decimal tongTien = data.Sum(ct => (ct.SanPham.GiaSP ?? 0) * (ct.SoLuong ?? 0));
            ViewBag.TongTien = tongTien;
            return View(data);
        }

        public ActionResult XoaKhoiGio(int maSP)
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];
            var gh = db.GioHangs.FirstOrDefault(g => g.MaUser == maUser);

            if (gh != null)
            {
                var chitiet = db.CTGHs.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSP == maSP);
                if (chitiet != null)
                {
                    db.CTGHs.DeleteOnSubmit(chitiet);
                    db.SubmitChanges();

                    // Cập nhật lại tổng tiền giỏ hàng
                    var dsCT = db.CTGHs.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
                    gh.GiaTriGioHang = dsCT.Sum(c => c.SoLuong * c.SanPham.GiaSP.GetValueOrDefault());
                    db.SubmitChanges();
                }
            }

            return RedirectToAction("XemGioHang");
        }
        public ActionResult CapNhatSoLuong(int maSP, int soLuongMoi)
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];
            var gh = db.GioHangs.FirstOrDefault(g => g.MaUser == maUser);

            if (gh != null)
            {
                // Tìm chi tiết giỏ hàng theo MaGioHang và MaSP
                var chitiet = db.CTGHs.FirstOrDefault(c => c.MaGioHang == gh.MaGioHang && c.MaSP == maSP);
                if (chitiet != null)
                {
                    // Cập nhật số lượng mới
                    if (soLuongMoi < 1)
                    {
                        soLuongMoi = 1;
                    }
                    chitiet.SoLuong = soLuongMoi;

                    db.SubmitChanges();

                    // Cập nhật tổng tiền giỏ hàng
                    var dsCT = db.CTGHs.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
                    gh.GiaTriGioHang = dsCT.Sum(c => c.SoLuong * c.SanPham.GiaSP.GetValueOrDefault());
                    db.SubmitChanges();
                }
            }

            return RedirectToAction("XemGioHang");
        }

        public ActionResult ThanhToan()
        {
            if (Session["MaUser"] == null)
                return RedirectToAction("Login", "TaiKhoan");

            int maUser = (int)Session["MaUser"];
            var gh = db.GioHangs.FirstOrDefault(g => g.MaUser == maUser);

            if (gh == null || !gh.CTGHs.Any())
                return RedirectToAction("XemGioHang");
            DonHang dh = new DonHang
            {
                MaUser = maUser,
                TrangThai = "Chưa Thanh Toán",
                TongGiaTriDonHang = 0
            };
            db.DonHangs.InsertOnSubmit(dh);
            db.SubmitChanges();
            // Tạo Hóa đơn tạm
            HoaDon hd = new HoaDon
            {
                MaUser = maUser

            };
            db.HoaDons.InsertOnSubmit(hd);
            db.SubmitChanges();

            // Tạo chi tiết hóa đơn tạm
            foreach (var ct in gh.CTGHs)
            {
                CTHD cthd = new CTHD
                {
                    MaHD = hd.MaHD,
                    MaSP = ct.MaSP,
                    SoLuong = ct.SoLuong,
                    NgayDat = DateTime.Now,
                    ThanhTien = ct.SoLuong * ct.SanPham.GiaSP.GetValueOrDefault()
                };
                db.CTHDs.InsertOnSubmit(cthd);
                db.SubmitChanges();
                ChiTietDonHang ctdh = new ChiTietDonHang
                {
                    MaDonHang = dh.MaDonHang,
                    MaSP = ct.MaSP,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.SanPham.GiaSP
                };
                db.ChiTietDonHangs.InsertOnSubmit(ctdh);
                db.SubmitChanges();
            }
            db.SubmitChanges();

            // Tính tổng tiền
            decimal tongTien = gh.CTGHs.Sum(c => (c.SanPham.GiaSP ?? 0) * (c.SoLuong ?? 0));
            dh.TongGiaTriDonHang = tongTien;
            db.SubmitChanges();

            // Redirect sang XacNhanThanhToan kèm tongTien
            return RedirectToAction("XacNhanThanhToan", new { maHD = hd.MaHD });
        }


        public ActionResult XacNhanThanhToan(int maHD)
        {
            var hd = db.HoaDons.FirstOrDefault(h => h.MaHD == maHD);
            if (hd == null)
                return RedirectToAction("XemGioHang");

            var cthd = db.CTHDs.Where(c => c.MaHD == maHD).ToList();


            return View(cthd);
        }


        [HttpPost]
        public ActionResult XacNhanThanhToan(int maHD, string sdtNhan, string diaChiNhan, string phuongThucThanhToan)
        {
            var hd = db.HoaDons.FirstOrDefault(h => h.MaHD == maHD);
            if (hd == null)
                return RedirectToAction("XemGioHang");
            int maUser = (int)Session["MaUser"];


            db.SubmitChanges();


            var dh = db.DonHangs.FirstOrDefault(d => d.MaUser == hd.MaUser && hd.MaHD == maHD);
            if (dh != null)
            {
                dh.TrangThai = "Đã Thanh Toán";
                db.SubmitChanges();
            }

            // Ghi vào bảng ThanhTien
            ThanhTien tt = new ThanhTien
            {
                MaUser = maUser,
                MaHD = hd.MaHD,
                SDTNhan = sdtNhan,
                DiaChiNhan = diaChiNhan,
                PhuongThucThanhToan = phuongThucThanhToan,
                TongThanhTien = dh.TongGiaTriDonHang.GetValueOrDefault()
            };
            db.ThanhTiens.InsertOnSubmit(tt);
            db.SubmitChanges();

            // Xóa giỏ hàng
            var gh = db.GioHangs.FirstOrDefault(g => g.MaUser == hd.MaUser);
            if (gh != null)
            {
                var ctghs = db.CTGHs.Where(c => c.MaGioHang == gh.MaGioHang).ToList();
                db.CTGHs.DeleteAllOnSubmit(ctghs);
                gh.GiaTriGioHang = 0;
                db.SubmitChanges();
            }

            return RedirectToAction("Index", "Home");
        }
        public ActionResult ThanhCong()
        {
            return View();

        }
        

    }
}