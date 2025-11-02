using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.MISAAttribute
{
    /// <summary>
    /// Lớp map thuộc tính tên cột trong database
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MISAColumnNameAttribute : Attribute
    {
        public string ColumnName { get; set; }
        public MISAColumnNameAttribute(string columnName)
        {
            ColumnName = columnName;
        }
    }
}
