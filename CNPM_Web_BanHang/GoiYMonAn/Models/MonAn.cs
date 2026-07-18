using GoiYMonAn.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("MonAn")]
public class MonAn
{
    [Key]
    public int MaMonAn { get; set; }
    public string TenMonAn { get; set; }
    public string HinhAnh { get; set; }
    public string ThoiGianNau { get; set; }
    public int SoNguoi { get; set; }
    public string CongThuc { get; set; }
    public string Tag { get; set; }
    public string LoaiMonAn { get; set; }
    public int Calo { get; set; }

    public ICollection<NguyenLieuMonAn> NguyenLieuMonAns { get; set; }
}
