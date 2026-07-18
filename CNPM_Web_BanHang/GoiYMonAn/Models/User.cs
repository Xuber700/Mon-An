using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Users")]
public class User
{
    [Key]  // quan trọng: khai báo primary key
    public int MaUser { get; set; }

    public string TenND { get; set; }
    public string SDT { get; set; }
    public string DiaChi { get; set; }
    public string Avatar { get; set; }

    // Navigation property
    public ICollection<MonAnYeuThich> MonAnYeuThichs { get; set; }
}