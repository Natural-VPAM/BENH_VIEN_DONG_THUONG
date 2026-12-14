using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class DichVuBUS
    {
        private readonly DichVuDAL _dal = new DichVuDAL();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public BusinessResult ValidateSoLuong(
        int soLuong)
        {
            if (soLuong <= 0)
            {
                return BusinessResult.Fail(
                    "Số lượng dịch vụ phải lớn hơn 0.");
            }

            return BusinessResult.Ok();
        }

        public decimal TinhThanhTien(
            int soLuong,
            decimal donGia)
        {
            return soLuong * donGia;
        }
    }
}
