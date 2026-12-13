using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietDonThuocDTO
    {
        public string MaDon { get; set; } = string.Empty;

        public string MaThuoc { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        public string CachDung { get; set; } = string.Empty;
    }
}
