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
    public class LichKhamBUS
    {
        private readonly LichKhamDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetDanhSachView();
        }

        public BusinessResult DatLich(
            LichKhamDTO lich)
        {
            if (string.IsNullOrWhiteSpace(
                lich.MaLich))
            {
                return BusinessResult.Fail(
                    "Mã lịch không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(
                lich.MaBN))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bệnh nhân.");
            }

            if (string.IsNullOrWhiteSpace(
                lich.MaBS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bác sĩ.");
            }

            if (lich.NgayKham <
                DateTime.Today)
            {
                return BusinessResult.Fail(
                    "Không thể đặt lịch trong quá khứ.");
            }

            if (_dal.BacSiDaCoLich(
                lich.MaBS,
                lich.NgayKham,
                lich.GioKham))
            {
                return BusinessResult.Fail(
                    "Bác sĩ đã có lịch khám.");
            }

            try
            {
                _dal.Insert(lich);

                return BusinessResult.Ok(
                    "Đặt lịch thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Update(
            LichKhamDTO lich)
        {
            if (string.IsNullOrWhiteSpace(
                lich.MaBN))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bệnh nhân.");
            }

            if (string.IsNullOrWhiteSpace(
                lich.MaBS))
            {
                return BusinessResult.Fail(
                    "Chưa chọn bác sĩ.");
            }

            try
            {
                _dal.Update(lich);

                return BusinessResult.Ok(
                    "Cập nhật lịch khám thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maLich)
        {
            try
            {
                _dal.Delete(maLich);

                return BusinessResult.Ok(
                    "Xóa lịch khám thành công.");
            }
            catch
            {
                return BusinessResult.Fail(
                    "Không thể xóa lịch khám.");
            }
        }
    }
}
