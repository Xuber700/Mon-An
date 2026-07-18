using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CNPM_Web_BanHang.Models
{
    public class OrderViewModel
    {
        public int MaDonHang { get; set; }
        public string TenKhachHang { get; set; }
        public decimal? TongTien { get; set; }
        public string TrangThai { get; set; }
        public int SoLuongSanPham { get; set; }
    }

    public class OrderDetailViewModel
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }
}