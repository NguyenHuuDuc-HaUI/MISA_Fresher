using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Repository cho thành phần lương 
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public class PaSalaryCompositionRepository : BaseRepository<PaSalaryComposition>, IPaSalaryCompositionRepository
    {
        public PaSalaryCompositionRepository(IConfiguration configuration) : base(configuration)
        {
        }

        /// <summary>
        /// Hàm kiểm tra sự tồn tại của thành phần lương theo Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(Guid id)
        {
            const string sql = @"SELECT 1 FROM pa_salary_composition 
                                 WHERE salary_composition_id = @id 
                                 LIMIT 1;";
            using var connection = new MySqlConnection(_connectionString);
            var result = await connection.ExecuteScalarAsync<int?>(sql, new { id });
            return result.HasValue; //kiểu nullable: trả về true nếu có giá trị, false nếu null
        }

        /// <summary>
        /// Hàm đếm có bao nhiêu thành phần lương khác đang phụ thuộc vào thành phần lương có Id truyền vào
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<int> CountDependentsAsync(Guid id)
        {
            const string sql = @"SELECT COUNT(1) 
                                 FROM pa_salary_composition 
                                 WHERE value_source_id = @id;";
            using var connection = new MySqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(sql, new { id });
        }

        /// <summary>
        /// Hàm lấy danh sách nguồn giá trị của thành phần lương để hiển thị lên dropdown
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync()
        {
            const string sql = @"
                SELECT 
                    salary_composition_id,
                    salary_composition_code,
                    salary_composition_name
                FROM pa_salary_composition
                WHERE salary_composition_is_active = 1
                ORDER BY salary_composition_code;";
            using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryAsync<PaSalaryCompositionValueSourceDto>(sql);
        }

        /// <summary>
        /// Hàm lọc thành phần lương theo trạng thái (active/inactive)
        /// </summary>
        /// <param name="isActive"></param>
        /// <returns></returns>
        public async Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive)
        {
            var sql = @"
                SELECT * 
                FROM pa_salary_composition
                WHERE salary_composition_is_active = @isActive
                ORDER BY salary_composition_code;";
            using var connection = new MySqlConnection(_connectionString);
            var result = await connection.QueryAsync<PaSalaryComposition>(sql, new { isActive });
            return result;
        }

        /// <summary>
        /// Hàm kiểm tra trùng mã thành phần lương (không phân biệt hoa/thường), có thể loại trừ 1 Id khi update
        /// UpdatedBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="code"></param>
        /// <param name="excludeId"></param>
        /// <returns></returns>
        public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
        {
            const string sql = @"
                SELECT 1
                FROM pa_salary_composition
                WHERE LOWER(salary_composition_code) = LOWER(@code)
                  AND (@excludeId IS NULL OR salary_composition_id <> @excludeId)
                LIMIT 1;";
            using var connection = new MySqlConnection(_connectionString);
            var result = await connection.ExecuteScalarAsync<int?>(sql, new
            {
                code = code?.Trim(),
                excludeId
            });
            return result.HasValue;
        }
    }
}
