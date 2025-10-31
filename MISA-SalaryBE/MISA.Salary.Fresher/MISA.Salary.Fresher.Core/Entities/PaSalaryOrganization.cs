using MISA.Salary.Fresher.Core.MISAAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Entities
{
    /// <summary>
    /// Lớp trung gian giữa thành phần lương và đơn vị áp dụng
    /// </summary>
    [MISATableNameAttribute("pa_salary_organization")]
    public class PaSalaryOrganization
    {
        /// <summary>
        /// Id đơn vị áp dụng - thành phần lương
        /// </summary>
        public Guid SalaryOrganizationId { get; set; }

        /// <summary>
        /// Id thành phần lương
        /// </summary>
        public Guid SalaryCompositionId { get; set; }

        /// <summary>
        /// Id đơn vị áp dụng
        /// </summary>
        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Người tạo bản ghi
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Ngày tạo bản ghi
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Người sửa bản ghi gần nhất
        /// </summary>
        public string ModifiedBy { get; set; }

        /// <summary>
        /// Ngày sửa bản ghi gần nhất
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}
