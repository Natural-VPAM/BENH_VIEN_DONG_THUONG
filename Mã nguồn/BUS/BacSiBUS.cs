using DAL;
using DTO;
using System;
using System.Data;

namespace BUS
{
    public class BacSiBUS
    {
        private readonly BacSiDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public BusinessResult Insert(
            BacSiDTO bacSi)
        {
            if (string.IsNullOrWhiteSpace(
                    bacSi.MaBS))
            {
                return BusinessResult.Fail(
                    "Mã bác sĩ không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(
                    bacSi.HoTen))
            {
                return BusinessResult.Fail(
                    "Họ tên không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(
                    bacSi.MaKhoa))
            {
                return BusinessResult.Fail(
                    "Chưa chọn khoa.");
            }

            if (bacSi.NgaySinh >
                DateTime.Today)
            {
                return BusinessResult.Fail(
                    "Ngày sinh không hợp lệ.");
            }

            try
            {
                _dal.Insert(bacSi);

                return BusinessResult.Ok(
                    "Thêm bác sĩ thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maBS)
        {
            try
            {
                _dal.Delete(maBS);

                return BusinessResult.Ok();
            }
            catch
            {
                return BusinessResult.Fail(
                    "Không thể xóa bác sĩ đã có dữ liệu khám chữa bệnh.");
            }
        }
    }
}
