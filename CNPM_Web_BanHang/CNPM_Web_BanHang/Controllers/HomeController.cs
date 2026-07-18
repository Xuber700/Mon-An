using CNPM_Web_BanHang.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Globalization;
using System.Text;
namespace CNPM_Web_BanHang.Controllers
{
    public class HomeController : Controller
    {

        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");
        public ActionResult Index()
        {
            var sanPhams = db.SanPhams.OrderBy(sp => sp.TenSP).ToList();
            var sessionObj = Session["User"];

            // Lấy tất cả món ăn từ database
            var allMonAnFromDb = db.MonAns.Select(m => new MonAnDTO
            {
                MaMonAn = m.MaMonAn,
                TenMonAn = m.TenMonAn,
                HinhAnh = m.HinhAnh,
                ThoiGianNau = m.ThoiGianNau,
                LoaiMonAn = m.LoaiMonAn,
                SoNguoi = m.SoNguoi ?? 0,
                Calo = m.Calo ?? 0
            }).ToList();

            // CHƯA LOGIN - CHỈ RANDOM
            if (sessionObj == null)
            {
                var randomMonAn = allMonAnFromDb
                    .OrderBy(x => Guid.NewGuid())
                    .Take(12)
                    .ToList();

                ViewBag.GoiYMonAn = null;
                ViewBag.RandomMonAn = randomMonAn;
                return View(sanPhams);
            }

            // ĐÃ LOGIN
            int maUser = 0;
            if (sessionObj is User user)
                maUser = user.MaUser;
            else if (sessionObj is Gmail gmail)
                maUser = (int)gmail.MaUser;

            // Lấy gợi ý từ API
            var goiYIds = new HashSet<int>();
            var finalList = new List<MonAnDTO>();

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);
                try
                {
                    // Lấy món yêu thích và gợi ý
                    var apiUrlYeuThich = $"https://localhost:7250/api/GoiYMonAn/GoiY/YeuThich/{maUser}";
                    var responseYeuThich = client.GetAsync(apiUrlYeuThich).Result;
                    if (responseYeuThich.IsSuccessStatusCode)
                    {
                        var jsonYeuThich = responseYeuThich.Content.ReadAsStringAsync().Result;
                        var dataYeuThich = JsonConvert.DeserializeObject<GoiYResponse>(jsonYeuThich);
                        if (dataYeuThich != null)
                        {
                            AddUniqueMonAn(finalList, goiYIds, dataYeuThich.MonYeuThich);
                            AddUniqueMonAn(finalList, goiYIds, dataYeuThich.GoiYMonAn);
                        }
                    }

                    // Lấy món từ giỏ hàng
                    var apiUrlGioHang = $"https://localhost:7250/api/GoiYMonAn/GoiY/{maUser}";
                    var responseGioHang = client.GetAsync(apiUrlGioHang).Result;
                    if (responseGioHang.IsSuccessStatusCode)
                    {
                        var jsonGioHang = responseGioHang.Content.ReadAsStringAsync().Result;
                        var dataGioHang = JsonConvert.DeserializeObject<List<MonAnDTO>>(jsonGioHang);
                        AddUniqueMonAn(finalList, goiYIds, dataGioHang);
                    }
                }
                catch { }
            }

            // Lấy random từ DB (loại bỏ món đã có trong gợi ý)
            var randomMonAn2 = allMonAnFromDb
                .Where(m => !goiYIds.Contains(m.MaMonAn))
                .OrderBy(x => Guid.NewGuid())
                .Take(12)
                .ToList();

            ViewBag.GoiYMonAn = finalList;
            ViewBag.RandomMonAn = randomMonAn2;
            return View(sanPhams);
        }

        private void AddUniqueMonAn(List<MonAnDTO> list, HashSet<int> ids, List<MonAnDTO> newMons)
        {
            if (newMons == null || !newMons.Any()) return;

            foreach (var mon in newMons)
            {
                if (ids.Add(mon.MaMonAn)) // Add trả về false nếu đã tồn tại
                {
                    list.Add(mon);
                }
            }
        }

        // THÊM ACTION MỚI - Chi tiết món ăn
        public ActionResult ChiTietMonAn(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var monAn = db.MonAns.FirstOrDefault(m => m.MaMonAn == id);

            if (monAn == null)
            {
                TempData["Error"] = "Không tìm thấy món ăn!";
                return RedirectToAction("Index");
            }

            var nguyenLieu = (from nl in db.NguyenLieuMonAns
                              join sp in db.SanPhams on nl.MaSP equals sp.MaSP
                              where nl.MaMonAn == id
                              select sp.TenSP).ToList();

            // KIỂM TRA MÓN ĐÃ YÊU THÍCH CHƯA
            var sessionObj = Session["User"];
            bool daYeuThich = false;

            if (sessionObj != null)
            {
                int maUser = 0;
                if (sessionObj is User user)
                    maUser = user.MaUser;
                else if (sessionObj is Gmail gmail)
                    maUser = (int)gmail.MaUser;

                daYeuThich = db.MonAnYeuThiches
                    .Any(m => m.MaUser == maUser && m.MaMonAn == id);
            }

            ViewBag.MonAn = monAn;
            ViewBag.NguyenLieu = nguyenLieu;
            ViewBag.DaYeuThich = daYeuThich; // Truyền trạng thái yêu thích

            return View();
        }
        /// Thêm món ăn vào danh sách yêu thích
        [HttpPost]
        public ActionResult ThemYeuThich(int id)
        {
            try
            {
                // Kiểm tra đăng nhập
                var sessionObj = Session["User"];
                if (sessionObj == null)
                {
                    TempData["Error"] = "Bạn cần đăng nhập để thêm món yêu thích!";
                    return RedirectToAction("Index", "Home");
                }

                // Lấy MaUser
                int maUser = 0;
                if (sessionObj is User user)
                    maUser = user.MaUser;
                else if (sessionObj is Gmail gmail)
                    maUser = (int)gmail.MaUser;

                // Kiểm tra món đã tồn tại chưa
                var daTonTai = db.MonAnYeuThiches
                    .Any(m => m.MaUser == maUser && m.MaMonAn == id);

                if (daTonTai)
                {
                    TempData["Info"] = "Món này đã có trong danh sách yêu thích!";
                    return RedirectToAction("Index", "Home");
                }

                // Thêm món yêu thích mới
                var yeuThich = new MonAnYeuThich
                {
                    MaUser = maUser,
                    MaMonAn = id,
                    NgayThem = DateTime.Now
                };

                db.MonAnYeuThiches.InsertOnSubmit(yeuThich);
                db.SubmitChanges();

                TempData["Success"] = "Đã thêm vào danh sách yêu thích!";
                return RedirectToAction("GoiY", "GoiY");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }
        /// Xóa món ăn khỏi danh sách yêu thích
        [HttpPost]
        public ActionResult XoaYeuThich(int id)
        {
            try
            {
                var sessionObj = Session["User"];
                if (sessionObj == null)
                {
                    TempData["Error"] = "Bạn cần đăng nhập!";
                    return RedirectToAction("Index", "Home");
                }

                int maUser = 0;
                if (sessionObj is User user)
                    maUser = user.MaUser;
                else if (sessionObj is Gmail gmail)
                    maUser = (int)gmail.MaUser;

                // Tìm món yêu thích
                var yeuThich = db.MonAnYeuThiches
                    .FirstOrDefault(m => m.MaUser == maUser && m.MaMonAn == id);

                if (yeuThich != null)
                {
                    db.MonAnYeuThiches.DeleteOnSubmit(yeuThich);
                    db.SubmitChanges();
                    TempData["Success"] = "Đã xóa khỏi danh sách yêu thích!";
                }

                return RedirectToAction("GoiY", "GoiY");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("GoiY", "GoiY");
            }
        }


        //// ------ Lọc và Tìm Kiếm
        public ActionResult LocVaTimKiem(string tuKhoa, int? maLoai, decimal? giaMin,
                                 decimal? giaMax, int? maXuatXu, string sapXep)
        {
            ViewBag.LoaiSP = db.LoaiSPs.ToList();
            ViewBag.XuatXu = db.XuatXus.ToList();

            var ds = db.SanPhams.AsQueryable();

            // Kiểm tra giá âm
            if (giaMin.HasValue && giaMin < 0)
            {
                ViewBag.Error = " ❌❌ Giá tối thiểu không được âm. ❌❌";
                return View(new List<SanPham>()); // trả view rỗng kèm lỗi (giữ dropdown và querystring)
            }

            if (giaMax.HasValue && giaMax < 0)
            {
                ViewBag.Error = "❌❌ Giá tối đa không được âm. ❌❌";
                return View(new List<SanPham>());
            }

            // Kiểm tra giaMin <= giaMax (nếu cả hai có giá trị)
            if (giaMin.HasValue && giaMax.HasValue && giaMin > giaMax)
            {
                ViewBag.Error = "❌❌ Giá tối thiểu phải nhỏ hơn hoặc bằng giá tối đa. ❌❌";
                return View(new List<SanPham>());
            }

           
            // Lọc theo loại
            if (maLoai.HasValue)
                ds = ds.Where(sp => sp.MaLoai == maLoai.Value);

            // Lọc theo xuất xứ
            if (maXuatXu.HasValue)
                ds = ds.Where(sp => sp.MaXuatXu == maXuatXu.Value);

            // Lọc theo giá
            if (giaMin.HasValue)
                ds = ds.Where(sp => sp.GiaSP >= giaMin.Value);

            if (giaMax.HasValue)
                ds = ds.Where(sp => sp.GiaSP <= giaMax.Value);

            // Đưa sang LINQ to Objects để xử lý không dấu
            var dsList = ds.AsEnumerable();

            // Tìm kiếm theo tên (không dấu)
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                string key = RemoveDiacritics(tuKhoa.ToLower());
                dsList = dsList.Where(sp =>
                    RemoveDiacritics(sp.TenSP.ToLower()).Contains(key)
                );
            }

            // Sắp xếp
            if (sapXep == "gia_thap_cao")
                dsList = dsList.OrderBy(sp => sp.GiaSP);
            else if (sapXep == "gia_cao_thap")
                dsList = dsList.OrderByDescending(sp => sp.GiaSP);
            else
                dsList = dsList.OrderBy(sp => sp.TenSP);

            return View(dsList.ToList());
        }


        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var chars = normalized
                .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                != System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(chars).Normalize(System.Text.NormalizationForm.FormC);
        }
    }
}