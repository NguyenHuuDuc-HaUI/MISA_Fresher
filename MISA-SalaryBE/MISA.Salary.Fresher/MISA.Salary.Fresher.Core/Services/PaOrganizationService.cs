using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Exceptions;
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
    /// Lớp service cho đơn vị công tác 
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    public class PaOrganizationService : BaseService<PaOrganization>, IPaOrganizationService
    {
        private readonly IPaOrganizationRepository _paOrganizationRepository;
        public PaOrganizationService(IPaOrganizationRepository paOrganizationRepository) : base(paOrganizationRepository)
        {
            _paOrganizationRepository = paOrganizationRepository;
        }
    }
}
