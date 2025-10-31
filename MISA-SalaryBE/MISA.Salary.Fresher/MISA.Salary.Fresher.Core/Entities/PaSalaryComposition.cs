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
    /// Lớp danh sách thành phần lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    [MISATableNameAttribute("pa_salary_composition")]
    public class PaSalaryComposition
    {
        /// <summary>
        /// Id thành phần lương
        /// </summary>
        [MISAColumnName("salary_composition_id")]
        public Guid? SalaryCompositionId { get; set; }

        /// <summary>
        /// Mã thành phần lương
        /// </summary>
        [MISAColumnName("salary_composition_code")]
        [Required]
        public string SalaryCompositionCode { get; set; }

        /// <summary>
        /// Tên thành phần lương
        /// </summary>
        [MISAColumnName("salary_composition_name")]
        [Required]
        public string SalaryCompositionName { get; set; }

        /// <summary>
        /// Loại thành phần lương
        /// </summary>
        [MISAColumnName("salary_composition_type")]
        [Required]
        public byte? SalaryCompositionType { get; set; }

        /// <summary>
        /// Tính chất TPL 
        /// </summary>
        [MISAColumnName("salary_composition_nature")]
        [Required]
        public byte? SalaryCompositionNature { get; set; }

        /// <summary>
        /// Loại tính chất theo thuế
        /// </summary>
        [MISAColumnName("nature_tax_type")]
        public byte? NatureTaxType { get; set; }

        /// <summary>
        /// Loại tính chất theo khấu trừ
        /// </summary>
        [MISAColumnName("nature_is_deductible")]
        public bool? NatureIsDeductible { get; set; }

        /// <summary>
        /// Định mức TPL danh mục hệ thống
        /// </summary>
        [MISAColumnName("salary_composition_standard")]
        public string? SalaryCompositionStandard { get; set; }

        /// <summary>
        /// Cho phép vượt định mức
        /// </summary>
        [MISAColumnName("salary_composition_is_standard")]
        public bool? SalaryCompositionIsStandard { get; set; }

        /// <summary>
        /// Kiểu giá trị TPL
        /// </summary>
        [MISAColumnName("salary_composition_value_type")]
        public byte? SalaryCompositionValueType { get; set; }

        /// <summary>
        /// Giá trị TPL 
        /// </summary>
        [MISAColumnName("salary_composition_value")]
        public byte? SalaryCompositionValue { get; set; }

        /// <summary>
        /// Công thức giá trị 
        /// </summary>
        [MISAColumnName("value_formula")]
        public string? ValueFormula { get; set; }

        /// <summary>
        /// Loại cấu trúc 
        /// </summary>
        [MISAColumnName("structure_type")]
        public byte? StructureType { get; set; }

        /// <summary>
        /// Cấp độ cấu trúc 
        /// </summary>
        [MISAColumnName("structure_level")]
        public byte? StructureLevel { get; set; }

        /// <summary>
        /// Id TPL cộng giá trị 
        /// </summary>
        [MISAColumnName("value_source_id")]
        public Guid? ValueSourceId { get; set; }

        /// <summary>
        /// Mô tả danh mục TPL
        /// </summary>
        [MISAColumnName("salary_composition_description")]
        public string? SalaryCompositionDescription { get; set; }

        /// <summary>
        /// Hiển thị trên bảng lương
        /// </summary>
        [MISAColumnName("salary_composition_display_payslip")]
        public byte? SalaryCompositionDisplayPayslip { get; set; }

        /// <summary>
        /// Nguồn tạo
        /// </summary>
        [MISAColumnName("salary_composition_source")]
        public byte? SalaryCompositionSource { get; set; }

        /// <summary>
        /// Trạng thái hoạt động của thành phần lương
        /// </summary>
        [MISAColumnName("salary_composition_is_active")]
        public bool SalaryCompositionIsActive { get; set; }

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
