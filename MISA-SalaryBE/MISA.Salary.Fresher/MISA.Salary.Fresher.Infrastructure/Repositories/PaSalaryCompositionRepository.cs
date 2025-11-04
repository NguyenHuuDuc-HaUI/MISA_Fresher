using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Exceptions;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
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
        public async Task<IEnumerable<MISA.Salary.Fresher.Core.DTOs.PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync()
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
            return await connection.QueryAsync<MISA.Salary.Fresher.Core.DTOs.PaSalaryCompositionValueSourceDto>(sql);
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

        /// <summary>
        /// Import từ danh mục hệ thống sang bảng doanh nghiệp trong 1 transaction
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="systemId"></param>
        /// <returns></returns>
        public async Task<PaSalaryComposition> ImportFromSystemAsync(Guid systemId)
        {
            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var tx = await connection.BeginTransactionAsync();

            try
            {
                #region "1) Đọc bản ghi hệ thống theo Id"
                const string getSysSql = @"
                                            SELECT 
                                                salary_system_id              AS SalarySystemId,
                                                salary_system_code            AS SalarySystemCode,
                                                salary_system_name            AS SalarySystemName,
                                                salary_system_type            AS SalarySystemType,
                                                salary_system_nature          AS SalarySystemNature,
                                                system_nature_tax_type        AS SystemNatureTaxType,
                                                system_nature_is_deductible   AS SystemNatureIsDeductible,
                                                salary_system_standard        AS SalarySystemStandard,
                                                salary_system_is_standard     AS SalarySystemIsStandard,
                                                salary_system_value_type      AS SalarySystemValueType,
                                                salary_system_value           AS SalarySystemValue,
                                                system_value_formula          AS SystemValueFormula,
                                                system_structure_type         AS SystemStructureType,
                                                system_structure_level        AS SystemStructureLevel,
                                                system_value_source_id        AS SystemValueSourceId,
                                                salary_system_description     AS SalarySystemDescription,
                                                salary_system_display_payslip AS SalarySystemDisplayPayslip,
                                                salary_system_source          AS SalarySystemSource,
                                                salary_system_is_active       AS SalarySystemIsActive
                                            FROM pa_salary_composition_system
                                            WHERE salary_system_id = @id
                                            LIMIT 1;";
                var sys = await connection.QueryFirstOrDefaultAsync<SysRow>(getSysSql, new { id = systemId }, tx);

                if (sys == null)
                    throw new ValidateException("Không tìm thấy thành phần lương trong danh mục hệ thống.");
                #endregion

                #region "2) Kiểm tra trùng mã trong bảng doanh nghiệp"
                const string dupSql = @"SELECT 1 FROM pa_salary_composition WHERE LOWER(salary_composition_code)=LOWER(@code) LIMIT 1;";
                var dup = await connection.ExecuteScalarAsync<int?>(dupSql, new { code = sys.SalarySystemCode }, tx);
                if (dup.HasValue)
                    throw new ValidateException("Mã thành phần lương đã tồn tại trong hệ thống.");
                #endregion

                #region "3) Thực hiện insert sang bảng doanh nghiệp"
                var newId = Guid.NewGuid();
                var now = DateTime.Now;
                const string insertSql = @"
                                            INSERT INTO pa_salary_composition
                                            (
                                                salary_composition_id,
                                                salary_composition_code,
                                                salary_composition_name,
                                                salary_composition_type,
                                                salary_composition_nature,
                                                nature_tax_type,
                                                nature_is_deductible,
                                                salary_composition_standard,
                                                salary_composition_is_standard,
                                                salary_composition_value_type,
                                                salary_composition_value,
                                                value_formula,
                                                structure_type,
                                                structure_level,
                                                value_source_id,
                                                salary_composition_description,
                                                salary_composition_display_payslip,
                                                salary_composition_source,
                                                salary_composition_is_active,
                                                created_by,
                                                created_date,
                                                modified_by,
                                                modified_date
                                            )
                                            VALUES
                                            (
                                                @Id,
                                                @Code,
                                                @Name,
                                                @Type,
                                                @Nature,
                                                @TaxType,
                                                @IsDeductible,
                                                @Standard,
                                                @IsStandard,
                                                @ValueType,
                                                @Value,
                                                @Formula,
                                                @StructType,
                                                @StructLevel,
                                                @ValueSourceId,
                                                @Description,
                                                @DisplayPayslip,
                                                @Source,
                                                @IsActive,
                                                @CreatedBy,
                                                @CreatedDate,
                                                @ModifiedBy,
                                                @ModifiedDate
                                            );";
                var insertParams = new
                {
                    Id = newId,
                    Code = sys.SalarySystemCode,
                    Name = sys.SalarySystemName,
                    Type = sys.SalarySystemType,
                    Nature = sys.SalarySystemNature,
                    TaxType = sys.SystemNatureTaxType,
                    IsDeductible = sys.SystemNatureIsDeductible,
                    Standard = sys.SalarySystemStandard,
                    IsStandard = sys.SalarySystemIsStandard,
                    ValueType = sys.SalarySystemValueType,
                    Value = sys.SalarySystemValue,
                    Formula = sys.SystemValueFormula,
                    StructType = sys.SystemStructureType,
                    StructLevel = sys.SystemStructureLevel,
                    ValueSourceId = sys.SystemValueSourceId,
                    Description = sys.SalarySystemDescription,
                    DisplayPayslip = sys.SalarySystemDisplayPayslip,
                    Source = sys.SalarySystemSource,
                    IsActive = sys.SalarySystemIsActive,
                    CreatedBy = "NHDUC",
                    CreatedDate = now,
                    ModifiedBy = "NHDUC",
                    ModifiedDate = now
                };

                await connection.ExecuteAsync(insertSql, insertParams, tx);
                #endregion

                #region "4) Cập nhật cờ is_used = 1 ở bảng hệ thống"
                const string markUsedSql = @"UPDATE pa_salary_composition_system SET salary_system_is_used = 1 WHERE salary_system_id = @id;";
                await connection.ExecuteAsync(markUsedSql, new { id = systemId }, tx);
                #endregion

                #region "5) Lấy bản ghi vừa chèn để trả về"
                const string getInsertedSql = @"SELECT * FROM pa_salary_composition WHERE salary_composition_id = @id;";
                var created = await connection.QueryFirstOrDefaultAsync<PaSalaryComposition>(getInsertedSql, new { id = newId }, tx);
                #endregion

                await tx.CommitAsync();
                return created!;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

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

        // NEW: GetById trong transaction (nếu truyền vào)
        public async Task<PaSalaryComposition?> GetByIdAsync(Guid id, IDbTransaction? transaction = null)
        {
            const string sql = @"SELECT * FROM pa_salary_composition WHERE salary_composition_id = @id LIMIT 1;";
            if (transaction != null)
            {
                return await transaction.Connection!.QueryFirstOrDefaultAsync<PaSalaryComposition>(sql, new { id }, transaction);
            }

            await using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<PaSalaryComposition>(sql, new { id });
        }

        /// <summary>
        /// NEW: Insert trong transaction (nếu truyền vào)
        /// UpdateBy: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public async Task<int> InsertAsync(PaSalaryComposition entity, IDbTransaction? transaction = null)
        {
            const string sql = @"
INSERT INTO pa_salary_composition
(
    salary_composition_id,
    salary_composition_code,
    salary_composition_name,
    salary_composition_type,
    salary_composition_nature,
    nature_tax_type,
    nature_is_deductible,
    salary_composition_standard,
    salary_composition_is_standard,
    salary_composition_value_type,
    salary_composition_value,
    value_formula,
    structure_type,
    structure_level,
    value_source_id,
    salary_composition_description,
    salary_composition_display_payslip,
    salary_composition_source,
    salary_composition_is_active,
    created_by,
    created_date,
    modified_by,
    modified_date
)
VALUES
(
    @SalaryCompositionId,
    @SalaryCompositionCode,
    @SalaryCompositionName,
    @SalaryCompositionType,
    @SalaryCompositionNature,
    @NatureTaxType,
    @NatureIsDeductible,
    @SalaryCompositionStandard,
    @SalaryCompositionIsStandard,
    @SalaryCompositionValueType,
    @SalaryCompositionValue,
    @ValueFormula,
    @StructureType,
    @StructureLevel,
    @ValueSourceId,
    @SalaryCompositionDescription,
    @SalaryCompositionDisplayPayslip,
    @SalaryCompositionSource,
    @SalaryCompositionIsActive,
    @CreatedBy,
    @CreatedDate,
    @ModifiedBy,
    @ModifiedDate
);";

            if (transaction != null)
            {
                return await transaction.Connection!.ExecuteAsync(sql, entity, transaction);
            }

            await using var connection = new MySqlConnection(_connectionString);
            return await connection.ExecuteAsync(sql, entity);
        }

        // Lớp ánh xạ tạm cho dòng hệ thống
        private sealed class SysRow
        {
            public Guid? SalarySystemId { get; set; }
            public string SalarySystemCode { get; set; }
            public string SalarySystemName { get; set; }
            public byte? SalarySystemType { get; set; }
            public byte? SalarySystemNature { get; set; }
            public byte? SystemNatureTaxType { get; set; }
            public bool? SystemNatureIsDeductible { get; set; }
            public string? SalarySystemStandard { get; set; }
            public bool? SalarySystemIsStandard { get; set; }
            public byte? SalarySystemValueType { get; set; }
            public byte? SalarySystemValue { get; set; }
            public string? SystemValueFormula { get; set; }
            public byte? SystemStructureType { get; set; }
            public byte? SystemStructureLevel { get; set; }
            public Guid? SystemValueSourceId { get; set; }
            public string? SalarySystemDescription { get; set; }
            public byte? SalarySystemDisplayPayslip { get; set; }
            public byte? SalarySystemSource { get; set; }
            public bool SalarySystemIsActive { get; set; }
        }
    }
}
