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
    public class PhieuKhamBUS
    {
        private readonly PhieuKhamDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public DataTable GetHoSoKham()
        {
            return _dal.GetHoSoKham();
        }

        public BusinessResult Insert(
            PhieuKhamDTO phieu)
        {
            if (phieu == null)
            {
                return BusinessResult.Fail(
                    "Thông tin phiếu khám không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(
                    phieu.MaPK))
            {
                return BusinessResult.Fail(
                    "Mã phiếu khám không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(
                    phieu.MaHS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn hồ sơ khám bệnh.");
            }

            if (string.IsNullOrWhiteSpace(
                    phieu.MaBS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bác sĩ.");
            }

            if (string.IsNullOrWhiteSpace(
                    phieu.ChanDoan))
            {
                return BusinessResult.Fail(
                    "Chưa nhập chẩn đoán.");
            }

            try
            {
                _dal.Insert(phieu);

                return BusinessResult.Ok(
                    "Lập phiếu khám thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Update(
            PhieuKhamDTO phieu)
        {
            if (phieu == null || string.IsNullOrWhiteSpace(phieu.MaPK))
            {
                return BusinessResult.Fail(
                    "Mã phiếu khám không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(phieu.MaHS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn hồ sơ khám bệnh.");
            }

            if (string.IsNullOrWhiteSpace(phieu.MaBS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bác sĩ.");
            }

            if (string.IsNullOrWhiteSpace(phieu.ChanDoan))
            {
                return BusinessResult.Fail(
                    "Chưa nhập chẩn đoán.");
            }

            try
            {
                if (_dal.Update(phieu) == 0)
                {
                    return BusinessResult.Fail(
                        "Không tìm thấy phiếu khám cần cập nhật.");
                }

                return BusinessResult.Ok(
                    "Cập nhật phiếu khám thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maPK)
        {
            if (string.IsNullOrWhiteSpace(maPK))
            {
                return BusinessResult.Fail(
                    "Mã phiếu khám không hợp lệ.");
            }

            try
            {
                if (_dal.Delete(maPK) == 0)
                {
                    return BusinessResult.Fail(
                        "Không tìm thấy phiếu khám cần xóa.");
                }

                return BusinessResult.Ok(
                    "Xóa phiếu khám thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }
    }
}
