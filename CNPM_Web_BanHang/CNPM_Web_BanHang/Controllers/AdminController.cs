using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

public class AdminController : Controller
{
    AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");

    // DASHBOARD
    public ActionResult Index()
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        return View();
    }

    public ActionResult Users(string idKeyword, string nameKeyword, string gmailKeyword, string role)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        var query =
            from u in db.Users
            join g in db.Gmails on u.MaUser equals g.MaUser
            join ur in db.UserRoles on u.MaUser equals ur.MaUser into urJoin
            from ur in urJoin.DefaultIfEmpty()
            join r in db.Roles on ur.RoleID equals r.RoleID into rJoin
            from r in rJoin.DefaultIfEmpty()
            select new UserViewModel
            {
                MaUser = u.MaUser,
                TenND = u.TenND,
                Gmail = g.TenGmail,
                SDT = u.SDT,
                DiaChi = u.DiaChi,
                Avatar = u.Avatar,
                RoleName = r != null ? r.RoleName : "USER"
            };

        // Thêm sắp xếp theo ID tăng dần
        query = query.OrderBy(x => x.MaUser);

        if (!string.IsNullOrEmpty(idKeyword))
        {
            if (int.TryParse(idKeyword, out int idSearch))
            {
                query = query.Where(x => x.MaUser == idSearch);
            }
        }

        if (!string.IsNullOrEmpty(nameKeyword))
        {
            query = query.Where(x => x.TenND.Contains(nameKeyword));
        }

        if (!string.IsNullOrEmpty(gmailKeyword))
        {
            query = query.Where(x => x.Gmail.Contains(gmailKeyword));
        }

        if (!string.IsNullOrEmpty(role))
        {
            query = query.Where(x => x.RoleName == role);
        }

        ViewBag.Roles = db.Roles.ToList();
        return View(query.ToList());


    }



    public ActionResult Edit(int id)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        var user = db.Users.FirstOrDefault(u => u.MaUser == id);
        if (user == null) return HttpNotFound();

        var gmail = db.Gmails.FirstOrDefault(g => g.MaUser == id);
        ViewBag.Gmail = gmail?.TenGmail;
        ViewBag.Roles = db.Roles.ToList();
        var userRole = db.UserRoles.FirstOrDefault(ur => ur.MaUser == id);
        if (userRole != null)
        {
            var role = db.Roles.FirstOrDefault(r => r.RoleID == userRole.RoleID);
            ViewBag.CurrentRole = role?.RoleName;
        }
        else
        {
            ViewBag.CurrentRole = "USER"; // hoặc role mặc định nếu user chưa có role
        }

        return View(user);
    }

    [HttpPost]
    public ActionResult Edit(int MaUser, string TenND, string SDT, string DiaChi, HttpPostedFileBase AvatarFile, int? RoleID)
    {

        var user = db.Users.FirstOrDefault(u => u.MaUser == MaUser);
        if (user == null) return HttpNotFound();

        var gmail = db.Gmails.FirstOrDefault(g => g.MaUser == MaUser);

        // Chặn admin system sửa role
        if (gmail != null && gmail.TenGmail == "admin@system.com")
        {
            user.TenND = TenND;
            user.SDT = SDT;
            user.DiaChi = DiaChi;

            // Xử lý avatar nếu có upload
            if (AvatarFile != null && AvatarFile.ContentLength > 0)
            {
                var fileName = Path.GetFileName(AvatarFile.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/avatars"), fileName);
                AvatarFile.SaveAs(path);
                user.Avatar = fileName;
            }

            db.SubmitChanges();
            return RedirectToAction("Users");
        }

        // Sửa thông tin user
        user.TenND = TenND;
        user.SDT = SDT;
        user.DiaChi = DiaChi;

        if (AvatarFile != null && AvatarFile.ContentLength > 0)
        {
            var fileName = Path.GetFileName(AvatarFile.FileName);
            var path = Path.Combine(Server.MapPath("~/Content/Avatar"), fileName);
            AvatarFile.SaveAs(path);
            user.Avatar = fileName;
        }

        db.SubmitChanges();

        // Sửa role nếu có
        if (RoleID.HasValue)
        {
            var userRole = db.UserRoles.FirstOrDefault(ur => ur.MaUser == MaUser);
            if (userRole != null)
            {
                db.UserRoles.DeleteOnSubmit(userRole);
            }
            db.UserRoles.InsertOnSubmit(new UserRole
            {
                MaUser = MaUser,
                RoleID = RoleID.Value
            });
            db.SubmitChanges();
        }

        return RedirectToAction("Users");
    }

    public ActionResult Delete(int id)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        var gmail = db.Gmails.FirstOrDefault(x => x.MaUser == id);

        if (gmail != null && gmail.TenGmail == "admin@system.com")
            return RedirectToAction("Users");

        var user = db.Users.FirstOrDefault(x => x.MaUser == id);
        var roles = db.UserRoles.Where(x => x.MaUser == id);
        var gms = db.Gmails.Where(x => x.MaUser == id);

        var oldRoles = db.UserRoles.Where(ur => ur.MaUser == id);
        db.UserRoles.DeleteAllOnSubmit(oldRoles);
        db.SubmitChanges();

        // Lấy role BLOCK
        var blockRole = db.Roles.FirstOrDefault(r => r.RoleName == "BLOCK");

        // Gán role BLOCK
        db.UserRoles.InsertOnSubmit(new UserRole
        {
            MaUser = id,
            RoleID = blockRole.RoleID
        });

        db.SubmitChanges();

        TempData["Success"] = "Đã chuyển quyền người dùng sang BLOCK";
        return RedirectToAction("Users");

    }

    public ActionResult Create()
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");
        ViewBag.Roles = db.Roles.ToList();
        return View();
    }

    [HttpPost]
    public ActionResult Create(string TenND, string Gmail, string Password, string SDT, string DiaChi, HttpPostedFileBase AvatarFile, int RoleID)
    {

        // Block email kiểu @system.com
        if (Gmail.EndsWith("@system.com", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Không thể tạo người dùng với Gmail đuôi @system.com";
            return RedirectToAction("Create");
        }
        // Kiểm tra email đã tồn tại
        if (db.Gmails.Any(gm => gm.TenGmail == Gmail))
        {
            TempData["Error"] = "Email này đã tồn tại, vui lòng chọn email khác";
            return RedirectToAction("Create");
        }
        if (IsValidEmail(Gmail))
        {
            TempData["Error"] = "Email này không hợp lệ, vui lòng chọn email khác";
            return RedirectToAction("Create");
        }
        if (db.Users.Any(gm => gm.SDT == SDT))
        {
            TempData["Error"] = "Số điện thoại này đã tồn tại, vui lòng chọn SDT khác";
            return RedirectToAction("Create");
        }
        if (SDT.Length != 10)
        {
            TempData["Error"] = "Số điện thoại phải có 10 số, vui lòng chọn SDT khác";
            return RedirectToAction("Create");
        }
        // Tạo user mới
        var u = new User
        {
            TenND = TenND,
            SDT = SDT,
            DiaChi = DiaChi
        };

        // Lưu avatar nếu có
        if (AvatarFile != null && AvatarFile.ContentLength > 0)
        {
            string fileName = Path.GetFileName(AvatarFile.FileName);
            string path = Path.Combine(Server.MapPath("~/Content/Avatar/"), fileName);
            AvatarFile.SaveAs(path);
            u.Avatar = fileName;
        }

        db.Users.InsertOnSubmit(u);
        db.SubmitChanges();

        // Tạo Gmail
        var g = new Gmail
        {
            TenGmail = Gmail,
            Password = Password,
            MaUser = u.MaUser
        };
        db.Gmails.InsertOnSubmit(g);
        db.SubmitChanges();

        // Gán role
        var userRole = new UserRole
        {
            MaUser = u.MaUser,
            RoleID = RoleID
        };
        db.UserRoles.InsertOnSubmit(userRole);
        db.SubmitChanges();

        TempData["Success"] = "Tạo người dùng mới thành công";
        return RedirectToAction("Users");
    }
    // --- QUẢN LÝ ĐƠN HÀNG ---

    // 1. Danh sách đơn hàng
    public ActionResult Orders(string statusKeyword)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        // Dùng LINQ join các bảng để lấy thông tin tổng quát
        var query = from dh in db.DonHangs
                    join u in db.Users on dh.MaUser equals u.MaUser
                    select new OrderViewModel
                    {
                        MaDonHang = dh.MaDonHang,
                        TenKhachHang = u.TenND,
                        TongTien = dh.TongGiaTriDonHang,
                        TrangThai = dh.TrangThai,
                        // Đếm số lượng sản phẩm trong đơn (Subquery)
                        SoLuongSanPham = (int)(db.ChiTietDonHangs
                       .Where(ct => ct.MaDonHang == dh.MaDonHang)
                       .Sum(ct => ct.SoLuong) ?? 0)
                        // ?? 0 để phòng trường hợp đơn hàng rỗng thì trả về 0
                    };

        // Lọc theo trạng thái (Dropdown list gửi lên)
        if (!string.IsNullOrEmpty(statusKeyword))
        {
            query = query.Where(o => o.TrangThai == statusKeyword);
        }

        // Sắp xếp đơn mới nhất lên đầu (theo ID giảm dần vì chưa có cột NgayDat)
        var listOrders = query.OrderByDescending(o => o.MaDonHang).ToList();

        // Tạo danh sách trạng thái để hiển thị lên Dropdown lọc
        ViewBag.StatusList = new List<string> { "Chờ xác nhận", "Đang giao", "Hoàn thành", "Huỷ" };

        return View(listOrders);
    }

    // 2. Xem chi tiết đơn hàng
    public ActionResult OrderDetails(int id)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        var donHang = db.DonHangs.FirstOrDefault(d => d.MaDonHang == id);
        if (donHang == null) return HttpNotFound();

        // Lấy thông tin khách hàng
        var user = db.Users.FirstOrDefault(u => u.MaUser == donHang.MaUser);

        // Lấy danh sách sản phẩm trong đơn (Join với bảng SanPham)
        var listProduct = from ct in db.ChiTietDonHangs
                          join sp in db.SanPhams on ct.MaSP equals sp.MaSP
                          where ct.MaDonHang == id
                          select new OrderDetailViewModel
                          {
                              MaSP = sp.MaSP,
                              TenSP = sp.TenSP,
                              HinhAnh = sp.ImageSP,
                              SoLuong = (int)ct.SoLuong,
                              DonGia = (decimal)ct.DonGia
                          };

        ViewBag.DonHang = donHang;
        ViewBag.KhachHang = user;
        return View(listProduct.ToList());
    }

    // 3. Cập nhật trạng thái đơn hàng (Xử lý POST từ trang Details)
    [HttpPost]
    public ActionResult UpdateOrderStatus(int MaDonHang, string TrangThai)
    {
        if (Session["Role"]?.ToString() != "ADMIN")
            return RedirectToAction("Login", "TaiKhoan");

        var donHang = db.DonHangs.FirstOrDefault(d => d.MaDonHang == MaDonHang);
        if (donHang != null)
        {
            // Logic kiểm tra (Tuỳ chọn): Không cho chuyển từ Huỷ về Đang giao...
            donHang.TrangThai = TrangThai;
            db.SubmitChanges();
            TempData["Success"] = "Cập nhật trạng thái thành công!";
        }
        else
        {
            TempData["Error"] = "Không tìm thấy đơn hàng.";
        }

        return RedirectToAction("OrderDetails", new { id = MaDonHang });
    }

    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }


}
