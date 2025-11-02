using MISA.Salary.Fresher.Core.DTOs;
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
    /// Service lấy dữ liệu cây tổ chức
    /// Created By: NHDUC (02/11/2025)
    /// </summary>
    public class OrganizationTreeService : IOrganizationTreeService
    {
        private readonly IOrganizationTreeRepository _organizationTreeRepository;
        public OrganizationTreeService(IOrganizationTreeRepository organizationTreeRepository)
        {
            _organizationTreeRepository = organizationTreeRepository;
        }
        public Task<List<OrganizationTree>> GetOrganizationTree()
        {
            return _organizationTreeRepository.GetOrganizationTree();
        }
    }
}
