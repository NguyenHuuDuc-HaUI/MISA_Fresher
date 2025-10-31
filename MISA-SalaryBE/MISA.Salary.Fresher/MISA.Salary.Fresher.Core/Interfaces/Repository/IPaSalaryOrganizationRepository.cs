using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    public interface IPaSalaryOrganizationRepository : IBaseRepository<PaSalaryOrganization>
    {
        /// <summary>
        /// Lấy đơn vị áp dụng theo Id thành phần lương
        /// </summary>
        /// <param name="salaryCompositionId"></param>
        /// <returns></returns>
        Task<IEnumerable<PaOrganization>> GetOrganizationsBySalaryId(Guid salaryCompositionId);
    }
}
