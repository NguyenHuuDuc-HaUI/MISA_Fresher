using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Repository cho bảng trung gian pa_salary_organization
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public class PaSalaryOrganizationRepository : BaseRepository<PaSalaryOrganization>, IPaSalaryOrganizationRepository
    {
        public PaSalaryOrganizationRepository(IConfiguration configuration) : base(configuration)
        {
        }

        /// <summary>
        /// Hàm lấy danh sách đơn vị công tác theo Id thành phần lương 
        /// </summary>
        /// <param name="salaryCompositionId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<PaOrganization>> GetOrganizationsBySalaryId(Guid salaryCompositionId)
        {
            var sqlCommand = @"
                            SELECT org.*
                            FROM pa_salary_organization so
                            INNER JOIN pa_organization org 
                                ON org.organization_id = so.organization_id
                            WHERE so.salary_composition_id = @salaryCompositionId";

            await using var connection = new MySqlConnection(_connectionString);
            var result = await connection.QueryAsync<PaOrganization>(sqlCommand, new { salaryCompositionId });
            return result;

        }
    }
}
