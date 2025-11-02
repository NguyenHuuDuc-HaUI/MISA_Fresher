using MISA.Salary.Fresher.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    /// <summary>
    /// Interface Repository lấy dữ liệu cây tổ chức
    /// Created By: NHDUC (02/11/2025)
    /// </summary>
    public interface IOrganizationTreeRepository
    {
        /// <summary>
        /// Lấy cây đơn vị áp dụng
        /// </summary>
        /// <returns>Danh sách cây đơn vị áp dụng</returns>
        Task<List<OrganizationTree>> GetOrganizationTree();
    }
}
