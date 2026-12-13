using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace BUS
{
    public class ThanhToanBUS
    {
        public decimal TinhTienBenhNhan(
        decimal tongTien,
        decimal bhyt)
        {
            return tongTien - bhyt;
        }

        public BusinessResult ValidateThanhToan(
            ThanhToanDTO thanhToan)
        {
            if (thanhToan.TongTien < 0)
            {
                return BusinessResult.Fail(
                    "Tổng tiền không hợp lệ.");
            }

            if (thanhToan.TienBHYT < 0)
            {
                return BusinessResult.Fail(
                    "Tiền BHYT không hợp lệ.");
            }

            if (thanhToan.TienBenhNhanTra < 0)
            {
                return BusinessResult.Fail(
                    "Tiền bệnh nhân trả không hợp lệ.");
            }

            decimal expected =
                thanhToan.TongTien
                - thanhToan.TienBHYT;

            if (expected !=
                thanhToan.TienBenhNhanTra)
            {
                return BusinessResult.Fail(
                    "Tổng tiền thanh toán không khớp.");
            }

            return BusinessResult.Ok();
        }
    }
}
