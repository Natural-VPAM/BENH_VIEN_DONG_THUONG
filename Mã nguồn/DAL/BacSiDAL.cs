using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BacSiDAL
    {
        private readonly DataProvider _dp = new DataProvider();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM BacSi ORDER BY HoTen");
        }

        public DataTable GetById(string maBS)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM BacSi WHERE MaBS=@MaBS",
                new SqlParameter("@MaBS", maBS));
        }

        public int Insert(BacSiDTO dto)
        {
            return _dp.ExecuteNonQuery(
                """
            INSERT INTO BacSi
            VALUES
            (
                @MaBS,@HoTen,@GioiTinh,@NgaySinh,
                @DienThoai,@DiaChi,@HocVi,
                @ChuyenMon,@MaKhoa
            )
            """,
                new SqlParameter("@MaBS", dto.MaBS),
                new SqlParameter("@HoTen", dto.HoTen),
                new SqlParameter("@GioiTinh", (object?)dto.GioiTinh ?? DBNull.Value),
                new SqlParameter("@NgaySinh", dto.NgaySinh.Date),
                new SqlParameter("@DienThoai", dto.DienThoai),
                new SqlParameter("@DiaChi", (object?)dto.DiaChi ?? DBNull.Value),
                new SqlParameter("@HocVi", (object?)dto.HocVi ?? DBNull.Value),
                new SqlParameter("@ChuyenMon", (object?)dto.ChuyenMon ?? DBNull.Value),
                new SqlParameter("@MaKhoa", dto.MaKhoa));
        }
    }
}
