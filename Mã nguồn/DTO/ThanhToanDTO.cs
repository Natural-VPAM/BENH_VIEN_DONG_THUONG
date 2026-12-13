using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ThanhToanDTO
    {
        public string MaTT { get; set; } = string.Empty;

        public string MaPK { get; set; } = string.Empty;

        public decimal TongTien { get; set; }

        public decimal TienBHYT { get; set; }

        public decimal TienBenhNhanTra { get; set; }

        public DateTime NgayThanhToan { get; set; }

        public string? HinhThucThanhToan { get; set; }
    }
}
