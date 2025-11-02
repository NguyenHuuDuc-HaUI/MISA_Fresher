using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.MISAAttribute
{
    /// <summary>
    /// Lớp map tên bảng trong database
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class MISATableNameAttribute: Attribute
    {
        public string TableName { get; set; }
        public MISATableNameAttribute( string tableName)
        {
            TableName = tableName;
        }
    }
}
