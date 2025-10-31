using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    public interface IPaSalaryCompositionRepository : IBaseRepository<PaSalaryComposition>
    {
        Task<bool> ExistsAsync(Guid id);
        Task<int> CountDependentsAsync(Guid id);
        Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync();
        Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive);
    }
}
