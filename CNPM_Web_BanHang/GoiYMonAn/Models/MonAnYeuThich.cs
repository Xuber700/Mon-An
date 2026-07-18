using GoiYMonAn.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("MonAnYeuThich")]
public class MonAnYeuThich
{
    [Key, Column(Order = 0)]
    public int MaUser { get; set; }

    [Key, Column(Order = 1)]
    public int MaMonAn { get; set; }

    public DateTime NgayThem { get; set; }

    // Navigation property
    public virtual MonAn MonAn { get; set; }
    public virtual User User { get; set; }
    public int Calo { get; internal set; }
}