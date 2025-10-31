namespace MISA.Salary.Fresher.Core.DTOs
{
    /// <summary>
    /// DTO hiển thị dropdown ValueSourceId
    /// </summary>
    public class PaSalaryCompositionValueSourceDto
    {
        public Guid SalaryCompositionId { get; set; }
        public string SalaryCompositionCode { get; set; }
        public string SalaryCompositionName { get; set; }
    }
}