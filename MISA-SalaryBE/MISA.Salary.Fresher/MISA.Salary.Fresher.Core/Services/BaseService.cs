using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Exceptions;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Services
{
    /// <summary>
    /// Lớp service xử lý các nghiệp vụ chung
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseService<T> : IBaseService<T> where T : class
    {
        protected readonly IBaseRepository<T> _baseRepository;
        public BaseService(IBaseRepository<T> baseRepository)
        {
            _baseRepository = baseRepository;
        }
        public virtual async Task<int> Add(T entity)
        {
            //throw new NotImplementedException();

            //Hàm tìm property Id kiểu Guid 
            var idProp = typeof(T).GetProperties()
                        .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                             && (p.PropertyType == typeof(Guid) || p.PropertyType == typeof(Guid?)));
            //Nếu có property Id thì xử lý tự sinh Guid 
            if (idProp != null)
            {
                var idValue = idProp.GetValue(entity);
                Guid idToUse;

                // Nếu null hoặc rỗng thì tạo Guid mới
                if (idValue == null || idValue.Equals(Guid.Empty))
                {
                    idToUse = Guid.NewGuid();
                }
                else
                {
                    idToUse = (Guid)idValue;
                    // Kiểm tra trùng DB
                    var exist = await _baseRepository.GetById(idToUse);
                    if (exist != null)
                    {
                        // Nếu trùng thì tạo Guid mới
                        idToUse = Guid.NewGuid();
                    }
                }

                idProp.SetValue(entity, idToUse);
            }
            SetAuditFields(entity, true);
            ValidateDataInsert(entity);
            return await _baseRepository.Add(entity);
        }

        public virtual async Task<int> Delete(Guid id)
        {
            //throw new NotImplementedException();
            return await _baseRepository.Delete(id);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            //throw new NotImplementedException();
            return await _baseRepository.GetAll();
        }

        public virtual async Task<T?> GetById(Guid id)
        {
            //throw new NotImplementedException();
            return await _baseRepository.GetById(id);
        }

        public virtual async Task<int> Update(Guid id, T entity)
        {
            //throw new NotImplementedException();
            var idProp = typeof(T).GetProperties()
                        .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                             && (p.PropertyType == typeof(Guid) || p.PropertyType == typeof(Guid?)));
            if (idProp != null)
            {
                idProp.SetValue(entity, id);
            }
            SetAuditFields(entity, false);
            ValidateDataUpdate(entity);
            return await _baseRepository.Update(id, entity);
        }

        // Phân trang chung: ép min=15, max=100
        public async Task<PagedResult<T>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? keyword = null,
            bool? isActive = null,
            string? sortBy = null,
            bool sortDesc = false)
        {
            // Khai báo biến chuẩn hóa pageNumber, pageSize
            var normalizedPageNumber = pageNumber <= 0 ? 1 : pageNumber;
            var normalizedPageSize = pageSize < 15 ? 15 : (pageSize > 100 ? 100 : pageSize);

            var (items, total) = await _baseRepository.GetPagedAsync(
                normalizedPageNumber, normalizedPageSize, keyword, isActive, sortBy, sortDesc);
            //Trả về kết quả phân trang dưới dạng PagedResult<T>
            return new PagedResult<T>
            {
                Items = items,
                TotalCount = total,
                PageNumber = normalizedPageNumber,
                PageSize = normalizedPageSize
            };
        }

        protected virtual void ValidateDataInsert(T entity)
        {
            ValidateCommon(entity);
        }
        protected virtual void ValidateDataUpdate(T entity)
        {
            ValidateCommon(entity);
        }
        // Chỉ validate các thuộc tính có gắn [Required]
        protected void ValidateCommon(T entity)
        {
            // Lấy tất cả các property của entity
            var type = typeof(T);
            var props = type.GetProperties();

            // Duyệt từng property để kiểm tra [Required]
            foreach (var prop in props)
            {
                // Nếu không có attribute [Required], bỏ qua
                if (!Attribute.IsDefined(prop, typeof(RequiredAttribute)))
                {
                    continue;
                }

                // Lấy giá trị của property
                var value = prop.GetValue(entity);

                // String: không được null/empty/whitespace
                if (prop.PropertyType == typeof(string))
                {
                    var str = value as string;
                    if (string.IsNullOrWhiteSpace(str))
                        throw new ValidateException($"{prop.Name} không được để trống!");
                    continue;
                }

                // Guid: không được null/Guid.Empty
                if (prop.PropertyType == typeof(Guid))
                {
                    if (value == null || (Guid)value == Guid.Empty)
                        throw new ValidateException($"{prop.Name} không được để trống!");
                    continue;
                }

                // Nullable<Guid> hoặc các nullable khác: không được null
                var underlying = Nullable.GetUnderlyingType(prop.PropertyType);
                if (underlying != null)
                {
                    if (value == null)
                        throw new ValidateException($"{prop.Name} không được để trống!");
                    continue;
                }

                // Các loại còn lại: không được null
                if (value == null)
                    throw new ValidateException($"{prop.Name} không được để trống!");
            }
        }

        /// <summary>
        /// Hàm thiết lập các trường default cho entity khi thêm mới hoặc sửa đổi
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isInsert"></param>
        protected void SetAuditFields(T entity, bool isInsert)
        {
            var now = DateTime.Now;
            const string defaultUser = "NHDUC";

            var type = typeof(T);
            var createdByProp = type.GetProperty("CreatedBy");
            var createdDateProp = type.GetProperty("CreatedDate");
            var modifiedByProp = type.GetProperty("ModifiedBy");
            var modifiedDateProp = type.GetProperty("ModifiedDate");

            if (isInsert)
            {
                createdByProp?.SetValue(entity, defaultUser);
                createdDateProp?.SetValue(entity, now);
            }

            modifiedByProp?.SetValue(entity, defaultUser);
            modifiedDateProp?.SetValue(entity, now);
        }
    }
}
