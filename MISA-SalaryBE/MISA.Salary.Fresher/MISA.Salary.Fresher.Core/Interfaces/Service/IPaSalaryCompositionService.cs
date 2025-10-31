using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Service
{
    public interface IPaSalaryCompositionService : IBaseService<PaSalaryComposition>
    {
        Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive);
        Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync();
    }
}
