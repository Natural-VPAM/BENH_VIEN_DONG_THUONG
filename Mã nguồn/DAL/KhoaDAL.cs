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
    public class KhoaDAL
    {
        private readonly DataProvider _dp = new DataProvider();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM Khoa ORDER BY TenKhoa");
        }

        public DataTable GetById(string maKhoa)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM Khoa WHERE MaKhoa=@MaKhoa",
                new SqlParameter("@MaKhoa", maKhoa));
        }

        public int Insert(KhoaDTO dto)
        {
            return _dp.ExecuteNonQuery(
                "INSERT INTO Khoa(MaKhoa,TenKhoa,MoTa) " +
                "VALUES(@MaKhoa,@TenKhoa,@MoTa)",
                new SqlParameter("@MaKhoa", dto.MaKhoa),
                new SqlParameter("@TenKhoa", dto.TenKhoa),
                new SqlParameter("@MoTa", dto.MoTa != null ? (object)dto.MoTa : DBNull.Value));
        }

        public int Update(KhoaDTO dto)
        {
            return _dp.ExecuteNonQuery(
                "UPDATE Khoa " +
                "SET TenKhoa=@TenKhoa, MoTa=@MoTa " +
                "WHERE MaKhoa=@MaKhoa",
                new SqlParameter("@MaKhoa", dto.MaKhoa),
                new SqlParameter("@TenKhoa", dto.TenKhoa),
                new SqlParameter("@MoTa", dto.MoTa != null ? (object)dto.MoTa : DBNull.Value));
        }

        public int Delete(string maKhoa)
        {
            return _dp.ExecuteNonQuery(
                "DELETE FROM Khoa WHERE MaKhoa=@MaKhoa",
                new SqlParameter("@MaKhoa", maKhoa));
        }
    }
}
