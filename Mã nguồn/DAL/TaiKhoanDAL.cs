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
    public class TaiKhoanDAL
    {
        private readonly DataProvider _dp = new();

        public DataTable DangNhap(
            string tenDangNhap)
        {
            return _dp.ExecuteQuery(
                """
            SELECT *
            FROM TaiKhoan
            WHERE TenDangNhap=@TenDangNhap
            """,
                new SqlParameter(
                    "@TenDangNhap",
                    tenDangNhap));
        }

        public bool TonTaiTenDangNhap(
            string tenDangNhap)
        {
            object? result =
                _dp.ExecuteScalar(
                """
            SELECT COUNT(*)
            FROM TaiKhoan
            WHERE TenDangNhap=@TenDangNhap
            """,
                new SqlParameter(
                    "@TenDangNhap",
                    tenDangNhap));

            return Convert.ToInt32(result) > 0;
        }
    }
}
