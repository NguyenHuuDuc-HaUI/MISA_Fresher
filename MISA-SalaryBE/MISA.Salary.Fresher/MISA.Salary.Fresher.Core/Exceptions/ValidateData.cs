using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Exceptions
{
    public class ValidateData
    {
        /// <summary>
        /// Hàm kiểm tra chuỗi không rỗng
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ValidateStringNotEmpty(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            return true;
        }
    }
}
