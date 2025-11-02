using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Lớp Repo lấy dữ liệu cây tổ chức
    /// Created By: NHDUC (02/11/2025)
    /// </summary>
    public class OrganizationTreeRepository : IOrganizationTreeRepository
    {
        private readonly string _connectionString;

        public OrganizationTreeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionDB");
        }

        /// <summary>
        /// Lấy cây tổ chức từ bảng pa_organization (dựa vào organization_parent_id)
        /// </summary>
        public async Task<List<OrganizationTree>> GetOrganizationTree()
        {
            // Truy vấn tất cả tổ chức từ DB theo dạng phẳng (với thông tin parent) để xây dựng cây ở phía server
            const string sql = @"
                SELECT 
                    organization_id          AS OrganizationId,
                    organization_code        AS OrganizationCode,
                    organization_name        AS OrganizationName,
                    organization_parent_id   AS OrganizationParentId
                FROM pa_organization
                ORDER BY organization_code;";
            // Sử dụng Dapper để truy vấn dữ liệu từ database 
            await using var connection = new MySqlConnection(_connectionString);
            // Lấy danh sách tổ chức dạng phẳng từ database
            var rows = (await connection.QueryAsync<OrganizationTree>(sql)).ToList();

            // Tạo map node theo Id
            var map = rows.ToDictionary(
                x => x.OrganizationId,
                x => new OrganizationTree
                {
                    OrganizationId = x.OrganizationId,
                    OrganizationCode = x.OrganizationCode,
                    OrganizationName = x.OrganizationName,
                    OrganizationParentId = x.OrganizationParentId,
                    items = new List<OrganizationTree>()
                });

            var roots = new List<OrganizationTree>();

            // Liên kết cha - con
            foreach (var node in map.Values)
            {
                // Nếu có parent thì thêm vào danh sách con của parent và ngược lại thì là root node
                if (node.OrganizationParentId.HasValue &&
                    map.TryGetValue(node.OrganizationParentId.Value, out var parent))
                {
                    parent.items!.Add(node);
                }
                else
                {
                    // Không có parent => root
                    roots.Add(node);
                }
            }

            // Sắp xếp children theo mã (tùy chọn)
            void SortTree(List<OrganizationTree> nodes)
            {
                // Sắp xếp nodes hiện tại theo OrganizationCode (tăng dần, không phân biệt hoa thường)
                nodes.Sort((a, b) => string.Compare(a.OrganizationCode, b.OrganizationCode, StringComparison.OrdinalIgnoreCase));
                foreach (var n in nodes)
                {
                    // Đệ quy sắp xếp con nếu có
                    if (n.items != null && n.items.Count > 0)
                        SortTree(n.items);
                }
            }
            SortTree(roots);

            return roots;
        }
    }
}
