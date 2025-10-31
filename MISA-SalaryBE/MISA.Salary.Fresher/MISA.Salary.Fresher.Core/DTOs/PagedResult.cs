using System;
using System.Collections.Generic;
using System.Linq;

namespace MISA.Salary.Fresher.Core.DTOs
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Array.Empty<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        // S? trang
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);

        // S? th? t? b?n ghi ?ang hi?n th?
        public int StartRecord => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;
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