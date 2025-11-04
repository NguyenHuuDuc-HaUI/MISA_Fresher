using MISA.Salary.Fresher.Core.Entities;
using System;
using System.Data;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    /// <summary>
    /// Interface Repository cho hệ thống cấu thành lương
    /// </summary>
    public interface IPaSalaryCompositionSystemRepository : IBaseRepository<PaSalaryCompositionSystem>
    {
        /// <summary>
        /// Thêm các hàm hỗ trợ transaction
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        Task<PaSalaryCompositionSystem?> GetByIdAsync(Guid id, IDbTransaction? transaction = null);
        Task<int> UpdateAsync(PaSalaryCompositionSystem entity, IDbTransaction? transaction = null);
    }
}
