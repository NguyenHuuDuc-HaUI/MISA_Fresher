using MISA.Salary.Fresher.Core.MISAAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Entities
{
    /// <summary>
    /// Lớp đơn vị áp dụng
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    [MISATableNameAttribute("pa_organization")]
    public class PaOrganization
    {
        /// <summary>
        /// Id đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_id")]
        public Guid? OrganizationId { get; set; }

        /// <summary>
        /// Mã đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_code")]
        [Required]
        public string OrganizationCode { get; set; }

        /// <summary>
        /// Tên đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_name")]
        [Required]
        public string OrganizationName { get; set; }

        /// <summary>
        /// Id đơn vị cha
        /// </summary>
        [MISAColumnName("organization_parent_id")]
        public Guid? OrganizationParentId { get; set; }

        /// <summary>
        /// Cấp bậc đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_level")]
        public int? OrganizationLevel { get; set; }

        /// <summary>
        /// Trạng thái hoạt động của đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_is_active")]
        public bool OrganizationIsActive { get; set; }

        /// <summary>
        /// Mô tả đơn vị áp dụng
        /// </summary>
        [MISAColumnName("organization_description")]
        public string? OrganizationDescription { get; set; }

        /// <summary>
        /// Người tạo bản ghi
        /// </summary>
        [MISAColumnName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Ngày tạo bản ghi
        /// </summary>
        [MISAColumnName("created_date")]
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Người sửa bản ghi gần nhất
        /// </summary>
        [MISAColumnName("modified_by")]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Ngày sửa bản ghi gần nhất
        /// </summary>
        [MISAColumnName("modified_date")]
        public DateTime? ModifiedDate { get; set; }
    }
}
