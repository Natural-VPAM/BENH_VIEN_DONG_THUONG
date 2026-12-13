using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DichVuDTO
    {
        public string MaDV { get; set; } = string.Empty;

        public string TenDV { get; set; } = string.Empty;

        public decimal DonGia { get; set; }

        public string? MoTa { get; set; }
    }
}
