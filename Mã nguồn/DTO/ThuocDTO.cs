using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ThuocDTO
    {
        public string MaThuoc { get; set; } = string.Empty;

        public string TenThuoc { get; set; } = string.Empty;

        public string DonViTinh { get; set; } = string.Empty;

        public decimal DonGia { get; set; }

        public int SoLuongTon { get; set; }
    }
}
