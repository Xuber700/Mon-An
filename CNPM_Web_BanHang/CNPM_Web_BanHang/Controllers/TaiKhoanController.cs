using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CNPM_Web_BanHang.Controllers
{
    public class TaiKhoanController : Controller
    {
        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");
        // GET: TaiKhoan
        public ActionResult login()
        {
            if (Session["User"] != null)
                return RedirectToAction("Index", "Home");

            return View();
        }
        public ActionResult LoginSubmit(FormCollection collect)
        {
            var email = collect["Email"]?.Trim();
            var pass = collect["MatKhau"]?.Trim();

            var kh = db.Gmails.FirstOrDefault(x => x.TenGmail == email && x.Password == pass);
            if (kh != null)
            {
                // Lấy role của user
                var userRole = (from ur in db.UserRoles
                                join r in db.Roles on ur.RoleID equals r.RoleID
                                where ur.MaUser == kh.MaUser
                                select r.RoleName).FirstOrDefault();

                // 👉 BLOCK = KHÔNG CHO ĐĂNG NHẬP
                if (userRole == "BLOCK")
                {
                    ViewBag.Error = "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.";
                    return View("Login");
                }

                // ====== ĐƯỢC ĐĂNG NHẬP ======
                Session["User"] = kh;
                Session["MaUser"] = kh.MaUser;

                var user = db.Users.FirstOrDefault(u => u.MaUser == kh.MaUser);
                Session["UserName"] = user?.TenND;

                // Gán role (mặc định USER)
                Session["Role"] = userRole ?? "USER";

                // Điều hướng
                if (Session["Role"].ToString() == "ADMIN")
                    return RedirectToAction("Index", "Admin");
                else
                    return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Thông tin đăng nhập không chính xác";
            return View("Login");
        }



        public ActionResult Register()
        {
            if (Session["User"] != null)
                return RedirectToAction("Index", "Home");

            return View();
        }
        [HttpPost]
        public ActionResult RegisterSubmit(FormCollection collect)
        {
            var hoten = collect["HoTen"];
            var sdt = collect["SDT"];
            var email = collect["Email"];
            var pass = collect["MatKhau"];
            var repass = collect["ReMatKhau"];
            var diachi = collect["DiaChi"];

            // Lưu lại dữ liệu đã nhập
            ViewBag.HoTen = hoten;
            ViewBag.SDT = sdt;
            ViewBag.Email = email;
            ViewBag.DiaChi = diachi;

            // Kiểm tra mật khẩu nhập lại
            if (pass != repass)
            {
                ViewBag.Error = "Mật khẩu nhập lại không trùng khớp!";
                return View("Register");
            }
            // Cần Database

            //Kiểm tra email tồn tại
            if (db.Gmails.Any(x => x.TenGmail == email))
            {
                ViewBag.Error = "Email đã tồn tại!";
                return View("Register");
            }

            // Kiểm tra SĐT tồn tại
            if (db.Users.Any(x => x.SDT == sdt))
            {
                ViewBag.Error = "Số điện thoại đã tồn tại!";
                return View("Register");
            }

            User kh = new User()
            {
                TenND = hoten,
                SDT = sdt,
                DiaChi = diachi
            };
            db.Users.InsertOnSubmit(kh);
            db.SubmitChanges();
            Gmail gm = new Gmail()
            {
                TenGmail = email,
                Password = pass,
                MaUser = kh.MaUser
            };
            db.Gmails.InsertOnSubmit(gm);
            db.SubmitChanges();

            Session["User"] = kh;
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Logout()
        {
            Session["User"] = null;
            return RedirectToAction("Login", "TaiKhoan");
        }
    }
}