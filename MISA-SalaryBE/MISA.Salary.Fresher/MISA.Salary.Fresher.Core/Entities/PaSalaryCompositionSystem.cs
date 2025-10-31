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
    /// Lớp danh mục hệ thống
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    [MISATableNameAttribute("pa_salary_composition_system")]
    public class PaSalaryCompositionSystem
    {
        /// <summary>
        /// Id danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_id")]
        public Guid? SalarySystemId { get; set; }

        /// <summary>
        /// Mã danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_code")]
        [Required]
        public string SalarySystemCode { get; set; }

        /// <summary>
        /// Tên TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_name")]
        [Required]
        public string SalarySystemName { get; set; }

        /// <summary>
        /// Loại TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_type")]
        public byte? SalarySystemType { get; set; }

        /// <summary>
        /// Tính chất TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_nature")]
        public byte? SalarySystemNature { get; set; }

        /// <summary>
        /// Loại tính chất theo thuế
        /// </summary>
        [MISAColumnName("system_nature_tax_type")]
        public byte? SystemNatureTaxType { get; set; }

        /// <summary>
        /// Loại tính chất theo khấu trừ
        /// </summary>
        [MISAColumnName("system_nature_is_deductible")]
        public bool? SystemNatureIsDeductible { get; set; }

        /// <summary>
        /// Định mức TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_standard")]
        public string? SalarySystemStandard { get; set; }

        /// <summary>
        /// Cho phép vượt định mức
        /// </summary>
        [MISAColumnName("salary_system_is_standard")]
        public bool? SalarySystemIsStandard { get; set; }

        /// <summary>
        /// Kiểu giá trị TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_value_type")]
        public byte? SalarySystemValueType { get; set; }

        /// <summary>
        /// Giá trị TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_value")]
        public byte? SalarySystemValue { get; set; }

        /// <summary>
        /// Công thức giá trị hệ thống
        /// </summary>
        [MISAColumnName("system_value_formula")]
        public string? SystemValueFormula { get; set; }

        /// <summary>
        /// Loại cấu trúc hệ thống
        /// </summary>
        [MISAColumnName("system_structure_type")]
        public byte? SystemStructureType { get; set; }

        /// <summary>
        /// Cấp độ cấu trúc hệ thống
        /// </summary>
        [MISAColumnName("system_structure_level")]
        public byte? SystemStructureLevel { get; set; }

        /// <summary>
        /// Id TPL cộng giá trị nguồn hệ thống
        /// </summary>
        [MISAColumnName("system_value_source_id")]
        public Guid? SystemValueSourceId { get; set; }

        /// <summary>
        /// Mô tả danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_description")]
        public string? SalarySystemDescription { get; set; }

        /// <summary>
        /// Hiển thị trên bảng lương
        /// </summary>
        [MISAColumnName("salary_system_display_payslip")]
        public byte? SalarySystemDisplayPayslip { get; set; }

        /// <summary>
        /// Nguồn tạo danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_system_source")]
        public byte? SalarySystemSource { get; set; }

        /// <summary>
        /// Đã được sử dụng trên bảng TPL hay chưa
        /// </summary>
        [MISAColumnName("salary_system_is_used")]
        public bool? SalarySystemIsUsed { get; set; }

        /// <summary>
        /// Trạng thái theo dõi
        /// </summary>
        [MISAColumnName("salary_system_is_active")]
        public bool SalarySystemIsActive { get; set; }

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
