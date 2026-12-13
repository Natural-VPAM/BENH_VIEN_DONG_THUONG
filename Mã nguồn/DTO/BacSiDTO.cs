using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class BacSiDTO
    {
        public string MaBS { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public string? GioiTinh { get; set; }

        public DateTime NgaySinh { get; set; }

        public string DienThoai { get; set; } = string.Empty;

        public string? DiaChi { get; set; }

        public string? HocVi { get; set; }

        public string? ChuyenMon { get; set; }

        public string MaKhoa { get; set; } = string.Empty;
    }
}
