using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class BenhNhanDAL
    {
        private readonly DataProvider _dp = new();

        #region SELECT

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM BenhNhan
            ORDER BY HoTen
            """);
        }

        public DataTable GetById(string maBN)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM BenhNhan
            WHERE MaBN=@MaBN
            """,
                new SqlParameter("@MaBN", maBN));
        }

        public DataTable Search(string keyword)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM BenhNhan
            WHERE
                MaBN LIKE @Keyword
                OR HoTen LIKE @Keyword
                OR CCCD LIKE @Keyword
                OR DienThoai LIKE @Keyword
            ORDER BY HoTen
            """,
                new SqlParameter("@Keyword",
                    $"%{keyword}%"));
        }

        public bool Exists(string maBN)
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM BenhNhan
            WHERE MaBN=@MaBN
            """,
                new SqlParameter("@MaBN", maBN));

            return Convert.ToInt32(result) > 0;
        }

        #endregion

        #region INSERT

        public int Insert(BenhNhanDTO bn)
        {
            using SqlConnection conn =
                _dp.GetConnection();

            using SqlCommand cmd =
                new("sp_ThemBenhNhan", conn);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MaBN", bn.MaBN);
            cmd.Parameters.AddWithValue("@HoTen", bn.HoTen);

            cmd.Parameters.AddWithValue(
                "@GioiTinh",
                (object?)bn.GioiTinh ??
                DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@NgaySinh",
                bn.NgaySinh.Date);

            cmd.Parameters.AddWithValue(
                "@CCCD",
                bn.CCCD);

            cmd.Parameters.AddWithValue(
                "@DiaChi",
                (object?)bn.DiaChi ??
                DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@DienThoai",
                bn.DienThoai);

            cmd.Parameters.AddWithValue(
                "@SoBHYT",
                (object?)bn.SoBHYT ??
                DBNull.Value);

            conn.Open();

            return cmd.ExecuteNonQuery();
        }

        #endregion

        #region UPDATE

        public int Update(BenhNhanDTO bn)
        {
            return _dp.ExecuteNonQuery(
                """
            UPDATE BenhNhan
            SET
                HoTen=@HoTen,
                GioiTinh=@GioiTinh,
                NgaySinh=@NgaySinh,
                CCCD=@CCCD,
                DiaChi=@DiaChi,
                DienThoai=@DienThoai,
                SoBHYT=@SoBHYT
            WHERE MaBN=@MaBN
            """,

                new SqlParameter("@MaBN", bn.MaBN),
                new SqlParameter("@HoTen", bn.HoTen),

                new SqlParameter("@GioiTinh",
                    (object?)bn.GioiTinh ??
                    DBNull.Value),

                new SqlParameter("@NgaySinh",
                    bn.NgaySinh.Date),

                new SqlParameter("@CCCD", bn.CCCD),

                new SqlParameter("@DiaChi",
                    (object?)bn.DiaChi ??
                    DBNull.Value),

                new SqlParameter("@DienThoai",
                    bn.DienThoai),

                new SqlParameter("@SoBHYT",
                    (object?)bn.SoBHYT ??
                    DBNull.Value)
            );
        }

        #endregion

        #region DELETE

        public int Delete(string maBN)
        {
            return _dp.ExecuteNonQuery(
                """
            DELETE FROM BenhNhan
            WHERE MaBN=@MaBN
            """,
                new SqlParameter("@MaBN", maBN));
        }

        #endregion

        #region COUNT

        public int Count()
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM BenhNhan
            """);

            return Convert.ToInt32(result);
        }

        #endregion
    }
}
