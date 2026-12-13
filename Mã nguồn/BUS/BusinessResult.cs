using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class BusinessResult
    {
        public bool Success { get; set; }

        public string Message { get; set; } =
            string.Empty;

        public static BusinessResult Ok(
            string message = "Thành công")
        {
            return new BusinessResult
            {
                Success = true,
                Message = message
            };
        }

        public static BusinessResult Fail(
            string message)
        {
            return new BusinessResult
            {
                Success = false,
                Message = message
            };
        }
    }
}
