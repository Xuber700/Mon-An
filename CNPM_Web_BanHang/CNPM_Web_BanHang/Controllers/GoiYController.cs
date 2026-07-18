using CNPM_Web_BanHang.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Mvc;

namespace CNPM_Web_BanHang.Controllers
{
    public class GoiYController : Controller
    {
        AppMarketDataContext db = new AppMarketDataContext("Data Source = DESKTOP-3JAT1U0\\SQLEXPRESS; Initial Catalog = QLBH; User ID = sa; Password=123;TrustServerCertificate=True");
        //lọc (Tên, Loại, Calo)
        private IEnumerable<MonAnDTO> ApplyFilters(
            IEnumerable<MonAnDTO> monAnList,
            string searchName,
            string loaiMonAn,
            int? minCalo,
            int? maxCalo)
        {
            var query = monAnList.AsQueryable();

            // Lọc theo Tên món ăn
            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(m => m.TenMonAn.ToLower().Contains(searchName.ToLower()));
            }

            // Lọc theo Loại món ăn
            if (!string.IsNullOrEmpty(loaiMonAn))
            {
                query = query.Where(m => m.LoaiMonAn == loaiMonAn);
            }

            // Lọc theo Calo
            if (minCalo.HasValue)
            {
                query = query.Where(m => m.Calo >= minCalo.Value);
            }
            if (maxCalo.HasValue)
            {
                query = query.Where(m => m.Calo <= maxCalo.Value);
            }

            return query.ToList();
        }

        public ActionResult GoiY(string searchName, string loaiMonAn, int? minCalo, int? maxCalo)
        {
            // --- 0. Chuẩn bị ban đầu và kiểm tra đăng nhập ---
            var sessionObj = Session["User"];
            if (sessionObj == null)
            {
                ViewBag.Error = "Bạn chưa đăng nhập";
                return View(new GoiYResponse
                {
                    MonYeuThich = new List<MonAnDTO>(),
                    GoiYMonAn = new List<MonAnDTO>()
                });
            }

            // Lưu các tham số lọc/tìm kiếm để truyền lại View
            ViewBag.SearchName = searchName;
            ViewBag.LoaiMonAn = loaiMonAn;
            ViewBag.MinCalo = minCalo;
            ViewBag.MaxCalo = maxCalo;

            int maUser = 0;
            if (sessionObj is User user)
                maUser = user.MaUser;
            else if (sessionObj is Gmail gmail)
                maUser = (int)gmail.MaUser;

            var apiUrlYeuThich = $"https://localhost:7250/api/GoiYMonAn/GoiY/YeuThich/{maUser}";
            var apiUrlGioHang = $"https://localhost:7250/api/GoiYMonAn/GoiY/{maUser}";

            var result = new GoiYResponse
            {
                MonYeuThich = new List<MonAnDTO>(),
                GoiYMonAn = new List<MonAnDTO>()
            };

            var allGoiYFromApi = new List<MonAnDTO>();
            var allYeuThichFromApi = new List<MonAnDTO>();
            var usedIds = new HashSet<int>();

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);
                try
                {
                    // 1. Gọi API món yêu thích (Lấy dữ liệu gốc)
                    var responseYeuThich = client.GetAsync(apiUrlYeuThich).Result;
                    if (responseYeuThich.IsSuccessStatusCode)
                    {
                        var jsonYeuThich = responseYeuThich.Content.ReadAsStringAsync().Result;
                        var dataYeuThich = JsonConvert.DeserializeObject<GoiYResponse>(jsonYeuThich);
                        if (dataYeuThich != null)
                        {
                            allYeuThichFromApi = dataYeuThich.MonYeuThich ?? new List<MonAnDTO>();
                            allGoiYFromApi.AddRange(dataYeuThich.GoiYMonAn ?? new List<MonAnDTO>());
                        }
                    }

                    // 2. Gọi API giỏ hàng (Lấy dữ liệu gốc)
                    var responseGioHang = client.GetAsync(apiUrlGioHang).Result;
                    if (responseGioHang.IsSuccessStatusCode)
                    {
                        var jsonGioHang = responseGioHang.Content.ReadAsStringAsync().Result;
                        var dataGioHang = JsonConvert.DeserializeObject<List<MonAnDTO>>(jsonGioHang);
                        if (dataGioHang != null && dataGioHang.Any())
                        {
                            allGoiYFromApi.AddRange(dataGioHang);
                        }
                    }

                    // --- ÁP DỤNG LỌC cho các món từ API ---

                    // Áp dụng lọc cho Món Yêu Thích
                    result.MonYeuThich = ApplyFilters(allYeuThichFromApi, searchName, loaiMonAn, minCalo, maxCalo).ToList();

                    // Áp dụng lọc cho Món Gợi Ý (từ API), sau đó loại bỏ trùng lặp
                    var filteredGoiYFromApi = ApplyFilters(allGoiYFromApi, searchName, loaiMonAn, minCalo, maxCalo);

                    // Lưu ID các món đã lọc
                    foreach (var mon in result.MonYeuThich)
                        usedIds.Add(mon.MaMonAn);

                    foreach (var mon in filteredGoiYFromApi)
                    {
                        if (usedIds.Add(mon.MaMonAn))
                        {
                            result.GoiYMonAn.Add(mon);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi khi gọi API: " + ex.Message;
                    // Tiếp tục thực hiện bước 3 nếu API lỗi
                }
            }

            // 3. Thêm món RANDOM từ database (áp dụng LỌC, TÌM KIẾM và loại bỏ món trùng)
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

            // Áp dụng LỌC và TÌM KIẾM cho tất cả món từ DB
            var filteredMonAnFromDb = ApplyFilters(allMonAnFromDb, searchName, loaiMonAn, minCalo, maxCalo);

            // Loại món đã có và Lấy RANDOM (chỉ lấy 12 món bổ sung)
            var randomMonAn = filteredMonAnFromDb
                .Where(m => !usedIds.Contains(m.MaMonAn)) // Loại món đã có trong MonYeuThich/GoiYMonAn
                .OrderBy(x => Guid.NewGuid())
                .Take(12)
                .ToList();

            // Gộp random vào GoiYMonAn
            result.GoiYMonAn.AddRange(randomMonAn);

            // Lấy danh sách các loại món ăn duy nhất để tạo dropdown trong View
            ViewBag.ListLoaiMonAn = db.MonAns.Select(m => m.LoaiMonAn).Distinct().ToList();

            return View(result);
        }
    }
}