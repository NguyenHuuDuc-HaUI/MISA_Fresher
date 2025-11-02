using System;
using System.Collections.Generic;
using System.Linq;

namespace MISA.Salary.Fresher.Core.DTOs
{
    /// <summary>
    /// Lớp DTO kết quả phân trang
    /// Created By: NHDUC (30/10/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Hàm chứa danh sách bản ghi trong trang hiện tại
        /// </summary>
        public IEnumerable<T> Items { get; set; } = Array.Empty<T>();

        /// <summary>
        /// Tổng số bản ghi
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Số trang hiện tại
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Số bản ghi trên mỗi trang
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Số trang
        /// </summary>
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);

        /// <summary>
        /// Số thứ tự bản ghi đang hiển thị
        /// </summary>
        public int StartRecord => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;

        /// <summary>
        /// Số thứ tự bản ghi kết thúc trong trang hiện tại
        /// </summary>
        public int EndRecord
        {
            get
            {
                if (TotalCount == 0) return 0;
                var count = Items is ICollection<T> c ? c.Count : Items.Count();
                return Math.Min(TotalCount, StartRecord + count - 1);
            }
        }
    }
}