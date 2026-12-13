using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class LichKhamDAL
    {
        private readonly DataProvider _dp = new();

        #region SELECT

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM LichKham
            ORDER BY NgayKham DESC,
                     GioKham DESC
            """);
        }

        public DataTable GetDanhSachView()
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM v_LichKham
            ORDER BY NgayKham DESC,
                     GioKham DESC
            """);
        }

        public DataTable GetById(string maLich)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM LichKham
            WHERE MaLich=@MaLich
            """,
                new SqlParameter("@MaLich", maLich));
        }

        public DataTable GetByBenhNhan(string maBN)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM LichKham
            WHERE MaBN=@MaBN
            ORDER BY NgayKham DESC
            """,
                new SqlParameter("@MaBN", maBN));
        }

        public DataTable GetByBacSi(string maBS)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM LichKham
            WHERE MaBS=@MaBS
            ORDER BY NgayKham DESC
            """,
                new SqlParameter("@MaBS", maBS));
        }

        #endregion

        #region INSERT

        public bool Insert(LichKhamDTO lich)
        {
            using SqlConnection conn =
                _dp.GetConnection();

            conn.Open();

            using SqlTransaction tran =
                conn.BeginTransaction();

            try
            {
                using SqlCommand cmd =
                    new(
                        "sp_DatLichKham",
                        conn,
                        tran);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@MaLich",
                    lich.MaLich);

                cmd.Parameters.AddWithValue(
                    "@MaBN",
                    lich.MaBN);

                cmd.Parameters.AddWithValue(
                    "@MaBS",
                    lich.MaBS);

                cmd.Parameters.AddWithValue(
                    "@NgayKham",
                    lich.NgayKham.Date);

                cmd.Parameters.AddWithValue(
                    "@GioKham",
                    lich.GioKham);

                cmd.ExecuteNonQuery();

                tran.Commit();

                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        #endregion

        #region UPDATE

        public int Update(LichKhamDTO lich)
        {
            return _dp.ExecuteNonQuery(
                """
            UPDATE LichKham
            SET
                MaBN=@MaBN,
                MaBS=@MaBS,
                NgayKham=@NgayKham,
                GioKham=@GioKham,
                TrangThai=@TrangThai
            WHERE MaLich=@MaLich
            """,

                new SqlParameter("@MaLich", lich.MaLich),
                new SqlParameter("@MaBN", lich.MaBN),
                new SqlParameter("@MaBS", lich.MaBS),

                new SqlParameter("@NgayKham",
                    lich.NgayKham.Date),

                new SqlParameter("@GioKham", lich.GioKham),

                new SqlParameter("@TrangThai",
                    lich.TrangThai)
            );
        }

        #endregion

        #region DELETE

        public int Delete(string maLich)
        {
            return _dp.ExecuteNonQuery(
                """
            DELETE FROM LichKham
            WHERE MaLich=@MaLich
            """,
                new SqlParameter("@MaLich", maLich));
        }

        #endregion

        #region CHECK

        public bool Exists(string maLich)
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM LichKham
            WHERE MaLich=@MaLich
            """,
                new SqlParameter("@MaLich", maLich));

            return Convert.ToInt32(result) > 0;
        }

        public bool BacSiDaCoLich(
            string maBS,
            DateTime ngayKham,
            TimeSpan gioKham)
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM LichKham
            WHERE
                MaBS=@MaBS
                AND NgayKham=@NgayKham
                AND GioKham=@GioKham
            """,

                new SqlParameter("@MaBS", maBS),

                new SqlParameter("@NgayKham",
                    ngayKham.Date),

                new SqlParameter("@GioKham",
                    gioKham));

            return Convert.ToInt32(result) > 0;
        }

        #endregion

        #region COUNT

        public int Count()
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM LichKham
            """);

            return Convert.ToInt32(result);
        }

        #endregion
    }
}
