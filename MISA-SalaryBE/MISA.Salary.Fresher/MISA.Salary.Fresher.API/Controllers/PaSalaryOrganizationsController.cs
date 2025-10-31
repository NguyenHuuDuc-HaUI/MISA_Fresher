using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.Interfaces.Service;

namespace MISA.Salary.Fresher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaSalaryOrganizationsController : ControllerBase
    {
        IPaSalaryOrganizationService _paSalaryOrganizationService;
        public PaSalaryOrganizationsController(IPaSalaryOrganizationService paSalaryOrganizationService)
        {
            _paSalaryOrganizationService = paSalaryOrganizationService;
        }
        [HttpGet("by-salary/{salaryCompositionId}")]
        public async Task<IActionResult> GetOrganizationsBySalaryCompositionId(Guid salaryCompositionId)
        {
            var organizations = await _paSalaryOrganizationService.GetOrganizationsBySalaryId(salaryCompositionId);
            if (organizations != null && organizations.Any())
            {
                return StatusCode(200, organizations);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không tìm thấy tổ chức nào cho cấu thành lương đã chỉ định.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }
    }
}
