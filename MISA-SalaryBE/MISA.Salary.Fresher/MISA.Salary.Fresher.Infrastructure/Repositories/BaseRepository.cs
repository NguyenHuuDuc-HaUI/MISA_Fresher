using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Core.MISAAttribute;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Lớp repository chung
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly string _connectionString;
        public BaseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionDB");
        }
        

        /// <summary>
        /// Hàm thêm mới bản ghi
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual async Task<int> Add(T entity)
        {
            //throw new NotImplementedException();
            var tableName = GetTableName();
            var props = typeof(T).GetProperties()
                .Where(p => p.PropertyType != typeof(Guid) || !p.Name.EndsWith("Id")) // bỏ Id nếu tự sinh
                .ToArray();

            var columnNames = string.Join(", ", props.Select(p => GetColumnName(p)));
            var paramNames = string.Join(", ", props.Select(p => "@" + p.Name));

            var sql = $"INSERT INTO {tableName} ({columnNames}) VALUES ({paramNames});";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            var affected = await connection.ExecuteAsync(sql, entity);
            return affected;
        }

        /// <summary>
        /// Hàm xóa bản ghi
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public virtual async Task<int> Delete(Guid id)
        {
            //throw new NotImplementedException();
            var tableName = GetTableName();

            // Lấy property kết thúc bằng "Id"
            var idProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                                     && p.PropertyType == typeof(Guid?));

            if (idProp == null)
                throw new Exception($"Không tìm thấy trường Id kiểu Guid trong entity {typeof(T).Name}.");

            var idColumn = GetColumnName(idProp);
            var sql = $"DELETE FROM {tableName} WHERE {idColumn} = @Id;";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
            return affectedRows;
        }
        
        /// <summary>
        /// Hàm lấy tất cả bản ghi
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<T>> GetAll()
        {
            //throw new NotImplementedException();
            var tableName = GetTableName();
            var sql = $"SELECT * FROM {tableName}";

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            var result = await connection.QueryAsync<T>(sql);
            return result;
        }

        /// <summary>
        /// Hàm lấy bản ghi theo Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public virtual async Task<T?> GetById(Guid id)
        {
            //throw new NotImplementedException();
            var tableName = GetTableName();
            var idProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                                     && (p.PropertyType == typeof(Guid) || p.PropertyType == typeof(Guid?)));

            if (idProp == null)
                throw new Exception($"Không tìm thấy trường Id kiểu Guid trong entity {typeof(T).Name}.");

            var idColumn = GetColumnName(idProp);
            var sql = $"SELECT * FROM {tableName} WHERE {idColumn} = @id;";

            await using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { id });
        }

        /// <summary>
        /// Hàm sửa bản ghi
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public virtual async Task<int> Update(Guid id, T entity)
        {
            //throw new NotImplementedException();
            var tableName = GetTableName();

            // Tìm property Id (so sánh chuỗi không phân biệt hoa thường)
            var idProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase));

            if (idProp == null)
                throw new Exception($"Không tìm thấy trường Id trong entity {typeof(T).Name}.");

            var idColumn = GetColumnName(idProp);

            // Tạo danh sách cột cần cập nhật (bỏ qua Id)
            var props = typeof(T).GetProperties()
                .Where(p => !p.Name.Equals(idProp.Name, StringComparison.OrdinalIgnoreCase));

            var setClause = string.Join(", ", props.Select(p => $"{GetColumnName(p)} = @{p.Name}"));
            var sql = $"UPDATE {tableName} SET {setClause} WHERE {idColumn} = @Id;";

            var parameters = new DynamicParameters();
            foreach (var prop in props)
            {
                parameters.Add($"@{prop.Name}", prop.GetValue(entity));
            }
            parameters.Add("@Id", id);

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            var affectedRows = await connection.ExecuteAsync(sql, parameters);
            return affectedRows;
        }

        /// <summary>
        /// Hàm phân trang, lọc, sắp xếp chung 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyword"></param>
        /// <param name="isActive"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDesc"></param>
        /// <returns></returns>
        public async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? keyword = null,
            bool? isActive = null,
            string? sortBy = null,
            bool sortDesc = false)
        {
            if (pageNumber <= 0) pageNumber = 1;
            // Clamp pageSize: min 15, max 100
            if (pageSize < 15) pageSize = 15;
            if (pageSize > 100) pageSize = 100;

            var skip = (pageNumber - 1) * pageSize;
            var tableName = GetTableName();
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Cột tìm kiếm: Code/Name (string)
            var searchProps = props
                .Where(p => p.PropertyType == typeof(string) &&
                            (p.Name.EndsWith("Code", StringComparison.OrdinalIgnoreCase) ||
                             p.Name.EndsWith("Name", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            // Cột trạng thái: IsActive (bool/bool?)
            string? isActiveColumn = null;
            var isActiveProp = props
                .FirstOrDefault(p =>
                    (p.PropertyType == typeof(bool) || p.PropertyType == typeof(bool?)) &&
                    p.Name.EndsWith("IsActive", StringComparison.OrdinalIgnoreCase));
            if (isActiveProp != null)
            {
                isActiveColumn = GetColumnName(isActiveProp);
            }

            // Cột sắp xếp
            string sortColumn = "created_date"; // fallback phổ biến
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var sortProp = props.FirstOrDefault(p => p.Name.Equals(sortBy, StringComparison.OrdinalIgnoreCase));
                if (sortProp != null)
                    sortColumn = GetColumnName(sortProp);
            }
            else
            {
                var codeProp = props.FirstOrDefault(p => p.Name.EndsWith("Code", StringComparison.OrdinalIgnoreCase));
                var nameProp = props.FirstOrDefault(p => p.Name.EndsWith("Name", StringComparison.OrdinalIgnoreCase));
                if (codeProp != null) sortColumn = GetColumnName(codeProp);
                else if (nameProp != null) sortColumn = GetColumnName(nameProp);
            }

            var whereClauses = new List<string>();
            var param = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(keyword) && searchProps.Any())
            {
                var likeParts = searchProps.Select(p => $"{GetColumnName(p)} LIKE @kw");
                whereClauses.Add("(" + string.Join(" OR ", likeParts) + ")");
                param.Add("kw", $"%{keyword}%");
            }

            if (isActive.HasValue && isActiveColumn != null)
            {
                whereClauses.Add($"{isActiveColumn} = @isActive");
                param.Add("isActive", isActive.Value);
            }

            var whereSql = whereClauses.Count > 0 ? " WHERE " + string.Join(" AND ", whereClauses) : string.Empty;

            var sqlData = $@"SELECT * FROM {tableName} {whereSql} 
                            ORDER BY {sortColumn} {(sortDesc ? "DESC" : "ASC")}
                            LIMIT @take OFFSET @skip;";

            var sqlCount = $@"SELECT COUNT(1) FROM {tableName} {whereSql};";

            param.Add("take", pageSize);
            param.Add("skip", skip);

            using var connection = new MySqlConnection(_connectionString);
            var items = await connection.QueryAsync<T>(sqlData, param);
            var total = await connection.ExecuteScalarAsync<int>(sqlCount, param);

            return (items, total);
        }

        /// <summary>
        /// Hàm lấy tên bảng từ attribute
        /// </summary>
        /// <returns></returns>
        protected string GetTableName()
        {
            var tableName = typeof(T).Name;
            var tableAttribute = (MISATableNameAttribute?)Attribute.GetCustomAttribute(typeof(T), typeof(MISATableNameAttribute));
            if (tableAttribute != null && !string.IsNullOrEmpty(tableAttribute.TableName))
            {
                tableName = tableAttribute.TableName;
            }
            return tableName;
        }
        
        /// <summary>
        /// Hàm lấy tên cột từ attribute
        /// </summary>
        /// <param name="prop"></param>
        /// <returns></returns>
        protected string GetColumnName(PropertyInfo prop)
        {
            var attr = (MISAColumnNameAttribute?)Attribute.GetCustomAttribute(prop, typeof(MISAColumnNameAttribute));
            return attr?.ColumnName ?? prop.Name.ToLower();
        }
    }
}
