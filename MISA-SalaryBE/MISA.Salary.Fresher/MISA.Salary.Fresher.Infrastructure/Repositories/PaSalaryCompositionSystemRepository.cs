using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MySqlConnector;
using System;
using System.Data;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Repository cho hệ thống cấu thành lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public class PaSalaryCompositionSystemRepository : BaseRepository<PaSalaryCompositionSystem>, IPaSalaryCompositionSystemRepository
    {
        public PaSalaryCompositionSystemRepository(IConfiguration configuration) : base(configuration)
        {
        }

        /// <summary>
        /// NEW: GetById trong transaction (nếu truyền vào)
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public async Task<PaSalaryCompositionSystem?> GetByIdAsync(Guid id, IDbTransaction? transaction = null)
        {
            const string sql = @"SELECT * FROM pa_salary_composition_system WHERE salary_system_id = @id LIMIT 1;";
            if (transaction != null)
            {
                return await transaction.Connection!.QueryFirstOrDefaultAsync<PaSalaryCompositionSystem>(sql, new { id }, transaction);
            }

            await using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<PaSalaryCompositionSystem>(sql, new { id });
        }

        /// <summary>
        /// NEW: Update cờ is_used (và thông tin sửa đổi) trong transaction (nếu truyền vào)
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(PaSalaryCompositionSystem entity, IDbTransaction? transaction = null)
        {
            const string sql = @"
UPDATE pa_salary_composition_system
SET 
    salary_system_is_used = @SalarySystemIsUsed,
    modified_by          = @ModifiedBy,
    modified_date        = @ModifiedDate
WHERE salary_system_id   = @SalarySystemId;";

            var param = new
            {
                entity.SalarySystemIsUsed,
                entity.ModifiedBy,
                entity.ModifiedDate,
                entity.SalarySystemId
            };

            if (transaction != null)
            {
                return await transaction.Connection!.ExecuteAsync(sql, param, transaction);
            }

            await using var connection = new MySqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, param);
        }
    }
}
