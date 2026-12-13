using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class LichKhamDTO
    {
        public string MaLich { get; set; } = string.Empty;

        public string MaBN { get; set; } = string.Empty;

        public string MaBS { get; set; } = string.Empty;

        public DateTime NgayKham { get; set; }

        public TimeSpan GioKham { get; set; }

        public string TrangThai { get; set; } = string.Empty;
    }
}
