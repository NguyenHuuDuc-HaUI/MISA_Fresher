using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    /// <summary>
    /// Interface Repository cho thành phần lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public interface IPaSalaryCompositionRepository : IBaseRepository<PaSalaryComposition>
    {
        Task<bool> ExistsAsync(Guid id);
        Task<int> CountDependentsAsync(Guid id);
        Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync();
        Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive);

        // Thêm: kiểm tra trùng mã (không phân biệt hoa/thường), có thể loại trừ 1 Id khi update
        Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
    }
}
