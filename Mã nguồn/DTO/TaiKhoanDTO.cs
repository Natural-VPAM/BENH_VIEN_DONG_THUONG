using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; } = string.Empty;

        public string MatKhau { get; set; } = string.Empty;

        public string VaiTro { get; set; } = string.Empty;

        public string? MaNV { get; set; }

        public string? MaBS { get; set; }
    }
}
