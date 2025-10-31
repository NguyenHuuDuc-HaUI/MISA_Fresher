using MISA.Salary.Fresher.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Interfaces.Service
{
    /// <summary>
    /// Lớp interface cho service chung
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IBaseService<T> where T : class
    {
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns></returns>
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
        /// Phân trang dùng chung cho mọi entity.
        /// </summary>
        Task<PagedResult<T>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? keyword = null,
            bool? isActive = null,
            string? sortBy = null,
            bool sortDesc = false);
    }
}
