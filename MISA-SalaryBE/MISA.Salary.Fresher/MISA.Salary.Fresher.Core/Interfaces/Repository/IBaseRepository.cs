using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Repository
{
    /// <summary>
    /// Lớp interface cho repository chung
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IBaseRepository<T> where T : class
    {
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns>Danh sách bản ghi</returns>
        Task<IEnumerable<T>> GetAll();

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<T?> GetById(Guid id);

        /// <summary>
        /// Thêm mới bản ghi
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<int> Add(T entity);

        /// <summary>
        /// Sửa bản ghi
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<int> Update(Guid id, T entity);

        /// <summary>
        /// Xóa bản ghi
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<int> Delete(Guid id);



        /// <summary>
        /// Phân trang, lọc, sắp xếp bản ghi 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyword">Tìm theo cột Code/Name</param>
        /// <param name="isActive">Trạng thái hoạt động</param>
        /// <param name="sortBy">Cột sắp xếp</param>
        /// <param name="sortDesc">Sắp xếp giảm dần</param>
        /// <returns></returns>
        Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? keyword = null,
            bool? isActive = null,
            string? sortBy = null,
            bool sortDesc = false);
    }
}
