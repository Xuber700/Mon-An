using Microsoft.EntityFrameworkCore;
using GoiYMonAn.Models;
namespace GoiYMonAn.Models
{
    public class QLBH : DbContext
    {
        public QLBH(DbContextOptions<QLBH> options)
            : base(options) { }

        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<MonAn> MonAns { get; set; }
        public DbSet<NguyenLieuMonAn> NguyenLieuMonAns { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<CTGH> CTGHs { get; set; }
        public DbSet<MonAnYeuThich> MonAnYeuThich { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite key cho CTGH
            modelBuilder.Entity<CTGH>()
                .HasKey(ct => new { ct.MaGioHang, ct.MaSP });

            // Composite key cho NguyenLieuMonAn
            modelBuilder.Entity<NguyenLieuMonAn>()
                .HasKey(nl => new { nl.MaMonAn, nl.MaSP });

            // Khai báo khóa composite cho bảng MonAnYeuThich
            modelBuilder.Entity<MonAnYeuThich>()
                .HasKey(m => new { m.MaUser, m.MaMonAn });

            // Quan hệ
            modelBuilder.Entity<CTGH>()
                .HasOne(ct => ct.MaGioHangNavigation)
                .WithMany(g => g.CTGHs)
                .HasForeignKey(ct => ct.MaGioHang);

            modelBuilder.Entity<CTGH>()
                .HasOne(ct => ct.MaSPNavigation)
                .WithMany(s => s.CTGHs)
                .HasForeignKey(ct => ct.MaSP);

            modelBuilder.Entity<NguyenLieuMonAn>()
                .HasOne(nl => nl.MonAn)
                .WithMany(m => m.NguyenLieuMonAns)
                .HasForeignKey(nl => nl.MaMonAn);

            modelBuilder.Entity<NguyenLieuMonAn>()
                .HasOne(nl => nl.SanPham)
                .WithMany(s => s.NguyenLieuMonAns)
                .HasForeignKey(nl => nl.MaSP);
        }
    }
}
