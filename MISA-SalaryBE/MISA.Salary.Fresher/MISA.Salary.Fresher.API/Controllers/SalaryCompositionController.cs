using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.DTOs;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.API.Controllers
{
    /// <summary>
    /// Controller cung cấp endpoint bổ sung cho thành phần lương theo yêu cầu
    /// </summary>
    [ApiController]
    [Route("api/salary-composition")]
    public class SalaryCompositionController : ControllerBase
    {
        private readonly IPaSalaryCompositionService _service;

        public SalaryCompositionController(IPaSalaryCompositionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Thêm một thành phần lương từ danh mục hệ thống sang bảng pa_salary_composition
        /// Quy trình:
        /// - Lấy bản ghi bên hệ thống theo Id
        /// - Sao chép dữ liệu sang bảng pa_salary_composition
        /// - Cập nhật is_used = 1 bên hệ thống
        /// - Thực hiện trong 1 transaction (Commit/Rollback)
        /// </summary>
        [HttpPost("from-system/{systemId:guid}")]
        public async Task<ActionResult<ResponseModel<PaSalaryComposition>>> AddFromSystem([FromRoute] Guid systemId)
        {
            var result = await _service.AddFromSystemAsync(systemId);

            if (!result.Success)
            {
                // Trả về 400 với thông điệp lỗi nghiệp vụ
                return BadRequest(result);
            }

            // Trả về 201 Created theo REST best practice
            return StatusCode(201, result);
        }
    }
}