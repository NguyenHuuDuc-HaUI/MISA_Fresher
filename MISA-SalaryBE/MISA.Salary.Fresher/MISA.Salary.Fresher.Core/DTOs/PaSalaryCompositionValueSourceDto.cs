namespace MISA.Salary.Fresher.Core.DTOs
{
    /// <summary>
    /// DTO hiển thị dropdown ValueSourceId
    /// Created By: NHDUC (29/10/2025)
    /// </summary>
    public class PaSalaryCompositionValueSourceDto
    {
        /// <summary>
        /// Id thành phần lương
        /// </summary>
        public Guid SalaryCompositionId { get; set; }

        /// <summary>
        /// Mã thành phần lương
        /// </summary>
        public string SalaryCompositionCode { get; set; }

        /// <summary>
        /// Tên thành phần lương
        /// </summary>
        public string SalaryCompositionName { get; set; }
    }
}