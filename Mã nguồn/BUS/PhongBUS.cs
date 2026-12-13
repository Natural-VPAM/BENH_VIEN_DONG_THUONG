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
    public class PhongBUS
    {
        private readonly PhongDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public BusinessResult Insert(
            PhongDTO phong)
        {
            if (string.IsNullOrWhiteSpace(
                    phong.MaPhong))
            {
                return BusinessResult.Fail(
                    "Mã phòng không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(
                    phong.TenPhong))
            {
                return BusinessResult.Fail(
                    "Tên phòng không được để trống.");
            }

            if (phong.Tang <= 0)
            {
                return BusinessResult.Fail(
                    "Tầng phải lớn hơn 0.");
            }

            if (string.IsNullOrWhiteSpace(
                    phong.MaKhoa))
            {
                return BusinessResult.Fail(
                    "Chưa chọn khoa.");
            }

            try
            {
                _dal.Insert(phong);

                return BusinessResult.Ok();
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Update(
            PhongDTO phong)
        {
            if (phong.Tang <= 0)
            {
                return BusinessResult.Fail(
                    "Tầng phải lớn hơn 0.");
            }

            try
            {
                _dal.Update(phong);

                return BusinessResult.Ok();
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maPhong)
        {
            try
            {
                _dal.Delete(maPhong);

                return BusinessResult.Ok();
            }
            catch
            {
                return BusinessResult.Fail(
                    "Không thể xóa phòng đang có dữ liệu liên quan.");
            }
        }
    }
}
