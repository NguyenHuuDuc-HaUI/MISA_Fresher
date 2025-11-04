using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Exceptions;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Data;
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
        private readonly IPaSalaryCompositionSystemRepository _paSalaryCompositionSystemRepository;
        private readonly IDbConnection _dbConnection;

        public PaSalaryCompositionService(
            IPaSalaryCompositionRepository paSalaryCompositionRepository,
            IPaSalaryCompositionSystemRepository paSalaryCompositionSystemRepository,
            IDbConnection dbConnection) 
            : base(paSalaryCompositionRepository)
        {
            _paSalaryCompositionRepository = paSalaryCompositionRepository;
            _paSalaryCompositionSystemRepository = paSalaryCompositionSystemRepository;
            _dbConnection = dbConnection;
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
        /// Import từ danh mục hệ thống sang pa_salary_composition trong 1 transaction.
        /// Các bước:
        /// 1) Lấy bản ghi hệ thống theo Id.
        /// 2) Sao chép dữ liệu sang entity mới của bảng pa_salary_composition.
        /// 3) Thêm mới bản ghi vào pa_salary_composition.
        /// 4) Cập nhật cờ is_used = 1 cho bản ghi hệ thống tương ứng.
        /// 5) Commit nếu thành công; rollback nếu có lỗi.
        /// Update By: NHDUC (04/11/2025)
        /// </summary>
        public async Task<ResponseModel<PaSalaryComposition>> AddFromSystemAsync(Guid systemId)
        {
            // Mở kết nối nếu cần (IDbConnection được inject từ DI)
            if (_dbConnection.State != System.Data.ConnectionState.Open)
            {
                _dbConnection.Open();
            }

            using var tran = _dbConnection.BeginTransaction(); // Bắt đầu transaction

            try
            {
                // 1) Lấy bản ghi hệ thống theo Id (trong transaction)
                var sys = await _paSalaryCompositionSystemRepository.GetByIdAsync(systemId, tran);
                if (sys == null)
                {
                    // Không tìm thấy => rollback và trả về lỗi
                    tran.Rollback();
                    return ResponseModel<PaSalaryComposition>.Fail("Không tìm thấy thành phần lương trong danh mục hệ thống.");
                }

                if (sys.SalarySystemIsUsed == true)
                {
                    tran.Rollback();
                    return ResponseModel<PaSalaryComposition>.Fail("Thành phần lương hệ thống đã được sử dụng.");
                }

                // 2) Ánh xạ dữ liệu sang entity của bảng pa_salary_composition
                var now = DateTime.UtcNow;
                var newEntity = new PaSalaryComposition
                {
                    // Gán Id mới
                    SalaryCompositionId = Guid.NewGuid(),

                    // Copy các trường tương ứng
                    SalaryCompositionCode = sys.SalarySystemCode,
                    SalaryCompositionName = sys.SalarySystemName,
                    SalaryCompositionType = sys.SalarySystemType,
                    SalaryCompositionNature = sys.SalarySystemNature,
                    NatureTaxType = sys.SystemNatureTaxType,
                    NatureIsDeductible = sys.SystemNatureIsDeductible,
                    SalaryCompositionStandard = sys.SalarySystemStandard,
                    SalaryCompositionIsStandard = sys.SalarySystemIsStandard,
                    SalaryCompositionValueType = sys.SalarySystemValueType,
                    SalaryCompositionValue = sys.SalarySystemValue,
                    ValueFormula = sys.SystemValueFormula,
                    StructureType = sys.SystemStructureType,
                    StructureLevel = sys.SystemStructureLevel,
                    ValueSourceId = sys.SystemValueSourceId,
                    SalaryCompositionDescription = sys.SalarySystemDescription,
                    SalaryCompositionDisplayPayslip = sys.SalarySystemDisplayPayslip,
                    SalaryCompositionSource = sys.SalarySystemSource,
                    SalaryCompositionIsActive = sys.SalarySystemIsActive,

                    // Thông tin tạo/sửa
                    CreatedBy = "SYSTEM_IMPORT",
                    CreatedDate = now,
                    ModifiedBy = "SYSTEM_IMPORT",
                    ModifiedDate = now
                };

                // (Tuỳ chọn) Kiểm tra trùng mã trong cùng transaction để đảm bảo tính duy nhất
                // Ở đây có thể gọi ExistsByCodeAsync (phiên bản có transaction nếu cần),
                // nhưng theo yêu cầu chỉ triển khai các hàm GetById/Insert/Update transaction-aware.
                // Có thể bỏ qua nếu DB ràng buộc unique hoặc nghiệp vụ không yêu cầu.

                // 3) Thêm mới vào pa_salary_composition (trong transaction)
                await _paSalaryCompositionRepository.InsertAsync(newEntity, tran);

                // 4) Cập nhật cờ is_used = 1 cho bản ghi hệ thống (trong transaction)
                sys.SalarySystemIsUsed = true;
                sys.ModifiedBy = "SYSTEM_IMPORT";
                sys.ModifiedDate = now;
                await _paSalaryCompositionSystemRepository.UpdateAsync(sys, tran);

                // 5) Commit transaction
                tran.Commit();

                // Trả về response thành công kèm dữ liệu vừa tạo
                return ResponseModel<PaSalaryComposition>.Ok(newEntity, "Thêm thành công từ danh mục hệ thống.");
            }
            catch (ValidateException vex)
            {
                // Lỗi validate => rollback và trả về message rõ ràng
                tran.Rollback();
                return ResponseModel<PaSalaryComposition>.Fail(vex.Message);
            }
            catch (Exception)
            {
                // Lỗi hệ thống => rollback và trả về message chung
                tran.Rollback();
                return ResponseModel<PaSalaryComposition>.Fail("Có lỗi xảy ra khi thêm từ danh mục hệ thống.");
            }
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
                throw new ValidateException("Mã thành phần đã tồn tại.");
        }
    }
}
