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
    public class ThuocDAL
    {
        private readonly DataProvider _dp = new();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM Thuoc ORDER BY TenThuoc");
        }

        public DataTable GetById(string maThuoc)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM Thuoc WHERE MaThuoc=@MaThuoc",
                new SqlParameter("@MaThuoc", maThuoc));
        }
    }
}
