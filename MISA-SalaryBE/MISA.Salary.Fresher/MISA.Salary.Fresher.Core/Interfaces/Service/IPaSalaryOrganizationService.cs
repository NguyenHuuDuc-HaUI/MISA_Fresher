using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Service
{
    /// <summary>
    /// Interface Service cho đơn vị công tác theo thành phần lương
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    public interface IPaSalaryOrganizationService : IBaseService<PaSalaryOrganization>
    {
        /// <summary>
        /// Lấy danh sách đơn vị theo Id thành phần lương
        /// </summary>
        /// <param name="salaryCompositionId"></param>
        /// <returns></returns>
        Task<IEnumerable<PaOrganization>> GetOrganizationsBySalaryId(Guid salaryCompositionId);
    }
}
