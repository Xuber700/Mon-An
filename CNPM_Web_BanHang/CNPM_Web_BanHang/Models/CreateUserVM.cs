using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CNPM_Web_BanHang.Models
{
    public class CreateUserVM
    {
            public string TenND { get; set; }
            public string Gmail { get; set; }
            public string Password { get; set; }
            public string SDT { get; set; }
            public string DiaChi { get; set; }
            public HttpPostedFileBase AvatarFile { get; set; }
            public int RoleID { get; set; }
    }
}