using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class ThanhToanDAL
    {
        private readonly DataProvider _dp = new();

        public DataTable GetAll()
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM ThanhToan");
        }

        public DataTable GetById(string maTT)
        {
            return _dp.ExecuteQuery(
                "SELECT * FROM ThanhToan WHERE MaTT=@MaTT",
                new SqlParameter("@MaTT", maTT));
        }
    }
}
