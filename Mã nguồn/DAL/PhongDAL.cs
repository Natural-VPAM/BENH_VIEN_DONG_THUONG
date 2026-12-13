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
    public class PhongDAL
    {
        private readonly DataProvider _dp = new();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery("SELECT * FROM Phong");
        }

        public DataTable GetById(string maPhong)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM Phong WHERE MaPhong=@MaPhong",
                new SqlParameter("@MaPhong", maPhong));
        }

        public int Insert(PhongDTO dto)
        {
            return _dp.ExecuteNonQuery(
                """
            INSERT INTO Phong
            VALUES
            (
                @MaPhong,
                @TenPhong,
                @Tang,
                @MaKhoa
            )
            """,
                new SqlParameter("@MaPhong", dto.MaPhong),
                new SqlParameter("@TenPhong", dto.TenPhong),
                new SqlParameter("@Tang", dto.Tang),
                new SqlParameter("@MaKhoa", dto.MaKhoa));
        }

        public int Update(PhongDTO dto)
        {
            return _dp.ExecuteNonQuery(
                """
            UPDATE Phong
            SET TenPhong=@TenPhong,
                Tang=@Tang,
                MaKhoa=@MaKhoa
            WHERE MaPhong=@MaPhong
            """,
                new SqlParameter("@MaPhong", dto.MaPhong),
                new SqlParameter("@TenPhong", dto.TenPhong),
                new SqlParameter("@Tang", dto.Tang),
                new SqlParameter("@MaKhoa", dto.MaKhoa));
        }

        public int Delete(string maPhong)
        {
            return _dp.ExecuteNonQuery(
                "DELETE FROM Phong WHERE MaPhong=@MaPhong",
                new SqlParameter("@MaPhong", maPhong));
        }
    }
}
