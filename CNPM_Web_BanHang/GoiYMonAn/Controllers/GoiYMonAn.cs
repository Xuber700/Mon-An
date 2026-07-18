using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GoiYMonAn.Models;

namespace GoiYMonAn.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoiYMonAnController : ControllerBase
    {
        private readonly QLBH db;

        public GoiYMonAnController(QLBH context)
        {
            db = context;
        }

        // DTO để trả về dữ liệu gọn, tránh vòng lặp
        public class MonAnDTO
        {
            public int MaMonAn { get; set; }
            public string TenMonAn { get; set; }
            public string HinhAnh { get; set; }
            public string ThoiGianNau { get; set; }
            public int SoNguoi { get; set; }
            public string CongThuc { get; set; }
            public string LoaiMonAn { get; set; }
            public int Calo { get; set; }
            public int Score { get; set; }
        }

        private int TinhDiem(MonAn m, List<int> spIds, HashSet<string> tenYeuThichKeywords, List<int> monYeuThichIds)
        {
            int score = 0;

            // Nguyên liệu trùng
            score += m.NguyenLieuMonAns.Count(nl => spIds.Contains(nl.MaSP)) * 2;

            // Tên món ăn trùng từ khóa
            score += m.TenMonAn.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.ToLower().Trim())
                .Count(word => tenYeuThichKeywords.Contains(word)) * 3;

            // Bonus nếu là món yêu thích
            if (monYeuThichIds.Contains(m.MaMonAn))
                score += 5;

            return score;
        }

        // GET: api/GoiYMonAn
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var monAns = await db.MonAns.ToListAsync();

            var monAnsDTO = monAns.Select(m => new MonAnDTO
            {
                MaMonAn = m.MaMonAn,
                TenMonAn = m.TenMonAn,
                HinhAnh = m.HinhAnh,
                ThoiGianNau = m.ThoiGianNau,
                SoNguoi = m.SoNguoi,
                CongThuc = m.CongThuc,
                LoaiMonAn = m.LoaiMonAn,
                Calo = m.Calo
            }).ToList();

            return Ok(monAnsDTO);
        }

        // GET: api/GoiYMonAn/GoiY/{maUser}
        [HttpGet("GoiY/{maUser}")]
        public async Task<IActionResult> GoiYMonAn(int maUser)
        {
            // Lấy giỏ hàng của user
            var gioHang = await db.GioHangs
                .Include(g => g.CTGHs)
                .ThenInclude(ct => ct.MaSPNavigation)
                .FirstOrDefaultAsync(g => g.MaUser == maUser);

            if (gioHang == null)
                return NotFound("User chưa có giỏ hàng");

            // Lấy danh sách MaSP trong giỏ hàng
            var spIds = gioHang.CTGHs.Select(ct => ct.MaSP).ToList();

            // Lấy danh sách MonAn có nguyên liệu trùng với MaSP trong giỏ hàng
            var monAns = await db.MonAns
                .Include(m => m.NguyenLieuMonAns)
                .ThenInclude(nl => nl.SanPham)
                .Where(m => m.NguyenLieuMonAns.Any(nl => spIds.Contains(nl.MaSP)))
                .ToListAsync();

            var monAnsDTO = monAns
                .Select(m => new MonAnDTO
                {
                    MaMonAn = m.MaMonAn,
                    TenMonAn = m.TenMonAn,
                    HinhAnh = m.HinhAnh,
                    ThoiGianNau = m.ThoiGianNau,
                    SoNguoi = m.SoNguoi,
                    CongThuc = m.CongThuc,
                    LoaiMonAn = m.LoaiMonAn,
                    Calo = m.Calo,
                    Score = m.NguyenLieuMonAns.Count(nl => spIds.Contains(nl.MaSP))
                })
                .OrderByDescending(x => x.Score)
                .ToList();

            return Ok(monAnsDTO);
        }

        [HttpGet("GoiY/YeuThich/{maUser}")]
        public async Task<IActionResult> GoiYTheoYeuThich(int maUser)
        {
            // Lấy giỏ hàng của user (để có spIds)
            var gioHang = await db.GioHangs
                .Include(g => g.CTGHs)
                .ThenInclude(ct => ct.MaSPNavigation)
                .FirstOrDefaultAsync(g => g.MaUser == maUser);

            var spIds = new List<int>();
            if (gioHang != null)
            {
                spIds = gioHang.CTGHs.Select(ct => ct.MaSP).ToList();
            }

            // Lấy danh sách món yêu thích của user
            var monYeuThich = await db.MonAnYeuThich
                .Where(m => m.MaUser == maUser)
                .Include(m => m.MonAn)
                .Select(m => new MonAnDTO
                {
                    MaMonAn = m.MonAn.MaMonAn,
                    TenMonAn = m.MonAn.TenMonAn,
                    HinhAnh = m.MonAn.HinhAnh,
                    ThoiGianNau = m.MonAn.ThoiGianNau,
                    SoNguoi = m.MonAn.SoNguoi,
                    CongThuc = m.MonAn.CongThuc,
                    LoaiMonAn = m.MonAn.LoaiMonAn,
                    Calo = m.MonAn.Calo
                })
                .ToListAsync();

            if (!monYeuThich.Any())
                return NotFound("User chưa có món yêu thích nào");

            // Lấy danh sách Id món yêu thích
            var monYeuThichIds = monYeuThich.Select(m => m.MaMonAn).ToList();

            // Lấy từ khóa từ tên món yêu thích
            var tenYeuThichKeywords = monYeuThich
                .SelectMany(m => m.TenMonAn.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Select(word => word.ToLower().Trim())
                .Where(word => word.Length > 1)
                .Distinct()
                .ToHashSet();

            // Lấy toàn bộ món ăn trong DB
            var allMonAns = await db.MonAns
                .Include(m => m.NguyenLieuMonAns)
                .ThenInclude(nl => nl.SanPham)
                .ToListAsync();

            var goiYMonAn = allMonAns
                .Where(m => !monYeuThichIds.Contains(m.MaMonAn))
                .Select(m => new MonAnDTO
                {
                    MaMonAn = m.MaMonAn,
                    TenMonAn = m.TenMonAn,
                    HinhAnh = m.HinhAnh,
                    ThoiGianNau = m.ThoiGianNau,
                    SoNguoi = m.SoNguoi,
                    CongThuc = m.CongThuc,
                    LoaiMonAn = m.LoaiMonAn,
                    Calo = m.Calo,
                    Score = TinhDiem(m, spIds, tenYeuThichKeywords, monYeuThichIds) // xuất Score ra API
                })
                .Where(x => x.Score > 0)
                .OrderByDescending(x => x.Score)
                .ToList();

            // Trả về kết quả cả món yêu thích và gợi ý
            return Ok(new
            {
                MonYeuThich = monYeuThich,
                GoiYMonAn = goiYMonAn
            });
        }
    }
}
