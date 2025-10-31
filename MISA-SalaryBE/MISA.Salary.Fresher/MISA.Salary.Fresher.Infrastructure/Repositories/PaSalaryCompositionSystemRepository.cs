using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    public class PaSalaryCompositionSystemRepository : BaseRepository<PaSalaryCompositionSystem>, IPaSalaryCompositionSystemRepository
    {
        public PaSalaryCompositionSystemRepository(IConfiguration configuration) : base(configuration)
        {
        }
    }
}
