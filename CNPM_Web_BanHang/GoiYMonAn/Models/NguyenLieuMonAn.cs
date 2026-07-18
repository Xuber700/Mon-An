using GoiYMonAn.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("NguyenLieuMonAn")]
public class NguyenLieuMonAn
{
    public int MaMonAn { get; set; }
    public MonAn MonAn { get; set; }

    public int MaSP { get; set; }
    public SanPham SanPham { get; set; }
}