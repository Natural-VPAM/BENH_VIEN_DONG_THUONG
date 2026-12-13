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
    public class DichVuDAL
    {
        private readonly DataProvider _dp = new();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM DichVu ORDER BY TenDV");
        }

        public DataTable GetById(string maDV)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM DichVu WHERE MaDV=@MaDV",
                new SqlParameter("@MaDV", maDV));
        }
    }
}
