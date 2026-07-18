using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPM_Web_BanHang.Models
{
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
    }

    public class GoiYResponse
    {
        public List<MonAnDTO> MonYeuThich { get; set; }
        public List<MonAnDTO> GoiYMonAn { get; set; }
    }
}