using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class BenhNhanDTO
    {
        public string MaBN { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public string? GioiTinh { get; set; }

        public DateTime NgaySinh { get; set; }

        public string CCCD { get; set; } = string.Empty;

        public string? DiaChi { get; set; }

        public string DienThoai { get; set; } = string.Empty;

        public string? SoBHYT { get; set; }

        public DateTime? NgayDangKy { get; set; }
    }
}
