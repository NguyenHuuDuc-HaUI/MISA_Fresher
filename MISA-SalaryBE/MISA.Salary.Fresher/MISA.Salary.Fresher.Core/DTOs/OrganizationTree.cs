using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.DTOs
{
    /// <summary>
    /// Lớp DTO cho cây đơn vị áp dụng
    /// Created By: NHDUC (02/11/2025)
    /// </summary>
    public class OrganizationTree
    {
        /// <summary>
        /// Id đơn vị áp dụng
        /// </summary>
        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Mã đơn vị áp dụng
        /// </summary>
        public string OrganizationCode { get; set; }

        /// <summary>
        /// Tên đơn vị áp dụng
        /// </summary>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Id đơn vị cha
        /// </summary>
        public Guid? OrganizationParentId { get; set; }

        /// <summary>
        /// Hàm chứa danh sách con của đơn vị áp dụng
        /// </summary>
        public List<OrganizationTree>? items { get; set; } = new List<OrganizationTree>();
    }
}
