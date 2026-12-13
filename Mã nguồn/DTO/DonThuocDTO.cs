using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DonThuocDTO
    {
        public string MaDon { get; set; } = string.Empty;

        public string MaPK { get; set; } = string.Empty;

        public DateTime? NgayLap { get; set; }
    }
}
