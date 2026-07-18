using GoiYMonAn.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CTGH")]
public class CTGH
{
    public int MaGioHang { get; set; }
    [ForeignKey("MaGioHang")]
    public GioHang MaGioHangNavigation { get; set; }

    public int MaSP { get; set; }
    [ForeignKey("MaSP")]
    public SanPham MaSPNavigation { get; set; }

    public int SoLuong { get; set; }
}
