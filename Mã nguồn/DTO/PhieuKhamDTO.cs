using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuKhamDTO
    {
        public string MaPK { get; set; } = string.Empty;

        public string MaHS { get; set; } = string.Empty;

        public string MaBS { get; set; } = string.Empty;

        public DateTime NgayKham { get; set; }

        public string? TrieuChung { get; set; }

        public string? ChanDoan { get; set; }

        public string? KetLuan { get; set; }
    }
}
