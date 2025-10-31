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
    public class PaSalaryCompositionSystemService : BaseService<PaSalaryCompositionSystem>, IPaSalaryCompositionSystemService
    {
        IPaSalaryCompositionSystemRepository _paSalaryCompositionSystemRepository;
        public PaSalaryCompositionSystemService(IPaSalaryCompositionSystemRepository paSalaryCompositionSystemRepository) : base(paSalaryCompositionSystemRepository)
        {
            _paSalaryCompositionSystemRepository = paSalaryCompositionSystemRepository;
        }
    }
}
