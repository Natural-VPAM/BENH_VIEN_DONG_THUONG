using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;

namespace BUS
{
    public class ThuocBUS
    {
        private readonly ThuocDAL _dal = new ThuocDAL();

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
                    "Số lượng thuốc phải lớn hơn 0.");
            }

            return BusinessResult.Ok();
        }

        public decimal TinhTien(
            int soLuong,
            decimal donGia)
        {
            return soLuong * donGia;
        }
    }
}
