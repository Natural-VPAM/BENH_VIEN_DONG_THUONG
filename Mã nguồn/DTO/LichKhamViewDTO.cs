using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class LichKhamViewDTO
    {
        public string MaLich { get; set; } = string.Empty;

        public string BenhNhan { get; set; } = string.Empty;

        public string BacSi { get; set; } = string.Empty;

        public DateTime NgayKham { get; set; }

        public TimeSpan GioKham { get; set; }

        public string TrangThai { get; set; } = string.Empty;
    }
}
