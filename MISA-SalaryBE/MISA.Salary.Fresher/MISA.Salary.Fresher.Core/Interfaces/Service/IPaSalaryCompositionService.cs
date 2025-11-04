using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Service
{
    /// <summary>
    /// Interface Service cho thành phần lương
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    public interface IPaSalaryCompositionService : IBaseService<PaSalaryComposition>
    {
        Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive);
        Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync();

        /// <summary>
        /// Thêm: import từ danh mục hệ thống sang pa_salary_composition với transaction
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="systemId"></param>
        /// <returns></returns>
        Task<ResponseModel<PaSalaryComposition>> AddFromSystemAsync(Guid systemId);
    }
}
