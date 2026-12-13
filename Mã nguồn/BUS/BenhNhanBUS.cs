using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class BenhNhanBUS
    {
        private readonly BenhNhanDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public BusinessResult Insert(
            BenhNhanDTO bn)
        {
            if (string.IsNullOrWhiteSpace(
                    bn.MaBN))
            {
                return BusinessResult.Fail(
                    "Mã bệnh nhân không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(
                    bn.HoTen))
            {
                return BusinessResult.Fail(
                    "Họ tên không được để trống.");
            }

            if (_dal.Exists(bn.MaBN))
            {
                return BusinessResult.Fail(
                    "Mã bệnh nhân đã tồn tại.");
            }

            try
            {
                _dal.Insert(bn);

                return BusinessResult.Ok(
                    "Thêm bệnh nhân thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Update(
            BenhNhanDTO bn)
        {
            if (string.IsNullOrWhiteSpace(
                    bn.MaBN))
            {
                return BusinessResult.Fail(
                    "Mã bệnh nhân không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(
                    bn.HoTen))
            {
                return BusinessResult.Fail(
                    "Họ tên không được để trống.");
            }

            try
            {
                _dal.Update(bn);

                return BusinessResult.Ok(
                    "Cập nhật thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maBN)
        {
            try
            {
                _dal.Delete(maBN);

                return BusinessResult.Ok(
                    "Xóa thành công.");
            }
            catch
            {
                return BusinessResult.Fail(
                    "Không thể xóa bệnh nhân đã có dữ liệu liên quan.");
            }
        }
    }
}
