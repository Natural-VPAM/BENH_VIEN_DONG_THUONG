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
    public class KhoaBUS
    {
        private readonly KhoaDAL _dal =
        new();

        public DataTable GetAll()
        {
            return _dal.GetAll();
        }

        public BusinessResult Insert(
            KhoaDTO khoa)
        {
            if (string.IsNullOrWhiteSpace(
                    khoa.MaKhoa))
            {
                return BusinessResult.Fail(
                    "Mã khoa không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(
                    khoa.TenKhoa))
            {
                return BusinessResult.Fail(
                    "Tên khoa không được để trống.");
            }

            try
            {
                _dal.Insert(khoa);

                return BusinessResult.Ok(
                    "Thêm khoa thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Update(
            KhoaDTO khoa)
        {
            if (string.IsNullOrWhiteSpace(
                khoa.TenKhoa))
            {
                return BusinessResult.Fail(
                    "Tên khoa không được để trống.");
            }

            try
            {
                _dal.Update(khoa);

                return BusinessResult.Ok(
                    "Cập nhật khoa thành công.");
            }
            catch (Exception ex)
            {
                return BusinessResult.Fail(
                    ex.Message);
            }
        }

        public BusinessResult Delete(
            string maKhoa)
        {
            try
            {
                _dal.Delete(maKhoa);

                return BusinessResult.Ok(
                    "Xóa khoa thành công.");
            }
            catch
            {
                return BusinessResult.Fail(
                    "Không thể xóa khoa đang được sử dụng.");
            }
        }
    }
}
