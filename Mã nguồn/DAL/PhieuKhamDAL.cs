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
    public class PhieuKhamDAL
    {
        private readonly DataProvider _dp = new DataProvider();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM PhieuKham");
        }

        public DataTable GetHoSoKham()
        {
            return _dp.ExecuteQuery(
                @"SELECT hs.MaHS, hs.MaHS + ' - ' + bn.HoTen AS HienThi
                  FROM HoSoKhamBenh hs
                  INNER JOIN BenhNhan bn ON bn.MaBN = hs.MaBN
                  ORDER BY hs.NgayTao DESC");
        }

        public DataTable GetById(string maPK)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM PhieuKham WHERE MaPK=@MaPK",
                new SqlParameter("@MaPK", maPK));
        }

        public int Insert(PhieuKhamDTO phieu)
        {
            return _dp.ExecuteNonQuery(
                @"INSERT INTO PhieuKham
                    (MaPK, MaHS, MaBS, NgayKham, TrieuChung, ChanDoan, KetLuan)
                  VALUES
                    (@MaPK, @MaHS, @MaBS, @NgayKham, @TrieuChung, @ChanDoan, @KetLuan)",
                new SqlParameter("@MaPK", phieu.MaPK),
                new SqlParameter("@MaHS", phieu.MaHS),
                new SqlParameter("@MaBS", phieu.MaBS),
                new SqlParameter("@NgayKham", phieu.NgayKham),
                new SqlParameter("@TrieuChung", (object)phieu.TrieuChung ?? DBNull.Value),
                new SqlParameter("@ChanDoan", (object)phieu.ChanDoan ?? DBNull.Value),
                new SqlParameter("@KetLuan", (object)phieu.KetLuan ?? DBNull.Value));
        }

        public int Update(PhieuKhamDTO phieu)
        {
            return _dp.ExecuteNonQuery(
                @"UPDATE PhieuKham
                  SET MaHS=@MaHS,
                      MaBS=@MaBS,
                      NgayKham=@NgayKham,
                      TrieuChung=@TrieuChung,
                      ChanDoan=@ChanDoan,
                      KetLuan=@KetLuan
                  WHERE MaPK=@MaPK",
                new SqlParameter("@MaPK", phieu.MaPK),
                new SqlParameter("@MaHS", phieu.MaHS),
                new SqlParameter("@MaBS", phieu.MaBS),
                new SqlParameter("@NgayKham", phieu.NgayKham),
                new SqlParameter("@TrieuChung", (object)phieu.TrieuChung ?? DBNull.Value),
                new SqlParameter("@ChanDoan", (object)phieu.ChanDoan ?? DBNull.Value),
                new SqlParameter("@KetLuan", (object)phieu.KetLuan ?? DBNull.Value));
        }

        public int Delete(string maPK)
        {
            return _dp.ExecuteNonQuery(
                "DELETE FROM PhieuKham WHERE MaPK=@MaPK",
                new SqlParameter("@MaPK", maPK));
        }
    }
}
