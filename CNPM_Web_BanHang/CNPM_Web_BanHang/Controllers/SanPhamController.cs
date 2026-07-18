using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace CNPM_Web_BanHang.Controllers
{
    public class SanPhamController : Controller
    {
        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");
        // GET: SanPham
        public ActionResult Index()
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");

            var sp = db.SanPhams.ToList();
            return View(sp);
        }
        // GET: SanPham/Details/5
        public ActionResult Details(int? id)
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");

            if (id == null) 
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SanPham sp = db.SanPhams.FirstOrDefault(x=> x.MaSP == id);
            if (sp == null) 
                return HttpNotFound();

            return View(sp);
        }
        public ActionResult Create()
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");
            LoadDropdown();
            return View();
        }

        // POST: SanPham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanPham sp, HttpPostedFileBase uploadImage)
        {
            if (ModelState.IsValid)
            {
                // Upload ảnh
                if (uploadImage != null && uploadImage.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(uploadImage.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                    uploadImage.SaveAs(path);
                    sp.ImageSP = fileName;
                }
                else
                {
                    sp.ImageSP = "no-image.png"; // ảnh mặc định
                }

                db.SanPhams.InsertOnSubmit(sp);
                db.SubmitChanges();

                TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            LoadDropdown();
            return View(sp);
        }

        // GET: SanPham/Edit/5
        public ActionResult Edit(int? id)
        {
            if (Session["Role"]?.ToString() != "ADMIN")
                return RedirectToAction("Login", "TaiKhoan");

            if (id == null) 
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SanPham sp = db.SanPhams.FirstOrDefault(x => x.MaSP == id);
            if (sp == null) 
                return HttpNotFound();

            LoadDropdown();
            return View(sp);
        }

        // POST: SanPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPham sp, HttpPostedFileBase uploadImage)
        {
            if (ModelState.IsValid)
            {
                var spDB = db.SanPhams.FirstOrDefault(x => x.MaSP == sp.MaSP);
                if (spDB == null)
                    return HttpNotFound();

                // Cập nhật dữ liệu
                spDB.TenSP = sp.TenSP;
                spDB.GiaSP = sp.GiaSP;
                spDB.MaLoai = sp.MaLoai;
                spDB.MaXuatXu = sp.MaXuatXu;
                spDB.MaDVT = sp.MaDVT;

                // Upload ảnh mới nếu có
                if (uploadImage != null && uploadImage.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(uploadImage.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                    uploadImage.SaveAs(path);
                    spDB.ImageSP = fileName;
                }
                // nếu không chọn ảnh mới → giữ ảnh cũ

                db.SubmitChanges();

                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            LoadDropdown();
            return View(sp);
        }

        // POST: SanPham/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            SanPham sp = db.SanPhams.FirstOrDefault(x => x .MaSP == id);
            if (sp != null)
            {
                
                db.SanPhams.DeleteOnSubmit(sp);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Xóa sản phẩm thành công!";
            }
            return RedirectToAction("Index");
        }
        private void LoadDropdown()
        {
            ViewBag.MaLoai = new SelectList(db.LoaiSPs, "MaLoai", "TenLoai");
            ViewBag.MaXuatXu = new SelectList(db.XuatXus, "MaXuatXu", "NoiXuatXu");
            ViewBag.MaDVT = new SelectList(db.DonViTinhs, "MaDVT", "TenDVT");
        }

    }
}