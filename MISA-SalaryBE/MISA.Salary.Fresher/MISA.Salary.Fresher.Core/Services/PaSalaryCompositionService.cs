using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Exceptions;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.Core.Services
{
    /// <summary>
    /// Service cho thành phần lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    public class PaSalaryCompositionService : BaseService<PaSalaryComposition>, IPaSalaryCompositionService
    {
        private readonly IPaSalaryCompositionRepository _paSalaryCompositionRepository;

        public PaSalaryCompositionService(IPaSalaryCompositionRepository paSalaryCompositionRepository) 
            : base(paSalaryCompositionRepository)
        {
            _paSalaryCompositionRepository = paSalaryCompositionRepository;
        }
        /// <summary>
        /// Hàm lấy danh sách nguồn giá trị của thành phần lương
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<PaSalaryCompositionValueSourceDto>> GetValueSourcesAsync()
        {
            return await _paSalaryCompositionRepository.GetValueSourcesAsync();
        }

        /// <summary>
        /// Hàm thêm mới thành phần lương
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task<int> Add(PaSalaryComposition entity)
        {
            await ValidateUniqueCodeAsync(entity);
            await ValidateValueSourceAsync(entity);
            return await base.Add(entity);
        }

        /// <summary>
        /// Hàm cập nhật thành phần lương
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="ValidateException"></exception>
        public override async Task<int> Update(Guid id, PaSalaryComposition entity)
        {
            if (entity.SalaryCompositionId.HasValue && entity.SalaryCompositionId.Value != id)
            {
                throw new ValidateException("Id trên route không khớp với Id trong dữ liệu.");
            }
            entity.SalaryCompositionId = id;

            await ValidateUniqueCodeAsync(entity);
            await ValidateValueSourceAsync(entity);
            return await base.Update(id, entity);
        }

        /// <summary>
        /// Hàm xóa thành phần lương
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ValidateException"></exception>
        public override async Task<int> Delete(Guid id)
        {
            var refCount = await _paSalaryCompositionRepository.CountDependentsAsync(id);
            if (refCount > 0)
            {
                throw new ValidateException("Không thể xóa: bản ghi đang được tham chiếu bởi thành phần lương khác (ValueSourceId).");
            }
            return await base.Delete(id);
        }

        /// <summary>
        /// Hàm lọc thành phần lương theo trạng thái hoạt động
        /// </summary>
        /// <param name="isActive"></param>
        /// <returns></returns>
        public async Task<IEnumerable<PaSalaryComposition>> FilterByStatusAsync(bool isActive)
        {
            return await _paSalaryCompositionRepository.FilterByStatusAsync(isActive);
        }

        /// <summary>
        /// Hàm kiểm tra tính hợp lệ của ValueSourceId
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="ValidateException"></exception>
        private async Task ValidateValueSourceAsync(PaSalaryComposition entity)
        {
            if (entity.ValueSourceId.HasValue)
            {
                // Không cho trỏ tới chính mình
                if (entity.SalaryCompositionId.HasValue && entity.SalaryCompositionId.Value == entity.ValueSourceId.Value)
                    throw new ValidateException("ValueSourceId không được trùng với chính thành phần lương.");

                // Phải tồn tại trong DB
                var exists = await _paSalaryCompositionRepository.ExistsAsync(entity.ValueSourceId.Value);
                if (!exists)
                    throw new ValidateException("ValueSourceId không tồn tại.");
            }
        }

        /// <summary>
        /// Hàm validate mã thành phần lương là duy nhất
        /// Update By: NHDUC (04/11/2025)
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="ValidateException"></exception>
        private async Task ValidateUniqueCodeAsync(PaSalaryComposition entity)
        {
            var code = entity.SalaryCompositionCode?.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                // [Required] trong BaseService sẽ xử lý rỗng/null, ở đây chỉ xử lý trùng
                return;
            }

            var excludeId = entity.SalaryCompositionId;
            var exists = await _paSalaryCompositionRepository.ExistsByCodeAsync(code, excludeId);
            if (exists)
                throw new ValidateException("Mã thành phần lương đã tồn tại.");
        }
    }
}
