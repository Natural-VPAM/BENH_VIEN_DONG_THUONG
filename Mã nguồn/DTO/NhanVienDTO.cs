using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVienDTO
    {
        public string MaNV { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public string? GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string? DienThoai { get; set; }

        public string? DiaChi { get; set; }

        public string ChucVu { get; set; } = string.Empty;
    }
}
