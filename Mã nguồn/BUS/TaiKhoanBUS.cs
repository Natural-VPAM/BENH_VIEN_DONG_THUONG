using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal =
        new();

        public static string HashPassword(
            string password)
        {
            using SHA256 sha =
                SHA256.Create();

            byte[] hash =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(
                        password));

            return Convert.ToHexString(
                hash);
        }

        public BusinessResult DangNhap(
            string tenDangNhap,
            string matKhau)
        {
            DataTable dt =
                _dal.DangNhap(tenDangNhap);

            if (dt.Rows.Count == 0)
            {
                return BusinessResult.Fail(
                    "Sai tài khoản.");
            }

            string storedHash =
                dt.Rows[0]["MatKhau"]
                .ToString()!;

            string inputHash =
                HashPassword(matKhau);

            if (!storedHash.Equals(
                    inputHash,
                    StringComparison
                        .OrdinalIgnoreCase))
            {
                return BusinessResult.Fail(
                    "Sai mật khẩu.");
            }

            return BusinessResult.Ok(
                "Đăng nhập thành công.");
        }
    }
}
