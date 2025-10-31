using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.MISAAttribute
{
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
