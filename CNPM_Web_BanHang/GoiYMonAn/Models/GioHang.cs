using GoiYMonAn.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GioHang")]
public class GioHang
{
    [Key]
    public int MaGioHang { get; set; }
    public int MaUser { get; set; }
    public decimal GiaTriGioHang { get; set; }

    public ICollection<CTGH> CTGHs { get; set; } = new List<CTGH>();
}
