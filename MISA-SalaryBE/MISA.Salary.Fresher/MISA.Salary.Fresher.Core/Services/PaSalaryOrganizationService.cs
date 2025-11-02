using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Services
{
    /// <summary>
    /// Service cho đơn vị công tác áp dụng thành phần lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public class PaSalaryOrganizationService : BaseService<PaSalaryOrganization>, IPaSalaryOrganizationService
    {
        private readonly IPaSalaryOrganizationRepository _paSalaryOrganizationRepository;
        public PaSalaryOrganizationService(IPaSalaryOrganizationRepository paSalaryOrganizationRepository) : base(paSalaryOrganizationRepository)
        {
            _paSalaryOrganizationRepository = paSalaryOrganizationRepository;
        }

        public async Task<IEnumerable<PaOrganization>> GetOrganizationsBySalaryId(Guid salaryCompositionId)
        {
            return await _paSalaryOrganizationRepository.GetOrganizationsBySalaryId(salaryCompositionId);
        }
    }
}
