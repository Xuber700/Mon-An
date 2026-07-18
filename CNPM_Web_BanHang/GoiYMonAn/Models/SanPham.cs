using GoiYMonAn.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
[Table("SanPham")]
public class SanPham
{
    [Key]
    public int MaSP { get; set; }
    public string TenSP { get; set; }
    public decimal GiaSP { get; set; }
    public int MaXuatXu { get; set; }
    public int MaLoai { get; set; }
    public int MaDVT { get; set; }
    public string ImageSP { get; set; }

    public ICollection<NguyenLieuMonAn> NguyenLieuMonAns { get; set; }
    public ICollection<CTGH> CTGHs { get; set; }
}
