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
    public class ThanhToanBUS
    {
        private readonly ThanhToanDAL _dal = new ThanhToanDAL();

        public DataTable GetById(string maTT)
        {
            return _dal.GetById(maTT);
        }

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

            if (string.IsNullOrWhiteSpace(thanhToan.MaTT))
                return BusinessResult.Fail("Mã thanh toán không được để trống.");

            if (string.IsNullOrWhiteSpace(thanhToan.MaPK))
                return BusinessResult.Fail("Chưa chọn phiếu khám.");

            if (thanhToan.TienBHYT > thanhToan.TongTien)
                return BusinessResult.Fail("Tiền BHYT không được vượt quá tổng tiền.");

            return BusinessResult.Ok();
        }

        public BusinessResult Insert(ThanhToanDTO thanhToan)
        {
            BusinessResult validation = ValidateThanhToan(thanhToan);
            if (!validation.Success)
                return validation;

            try
            {
                _dal.Insert(thanhToan);
                return BusinessResult.Ok("Lưu thanh toán thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(ex.Message);
            }
        }
    }
}
