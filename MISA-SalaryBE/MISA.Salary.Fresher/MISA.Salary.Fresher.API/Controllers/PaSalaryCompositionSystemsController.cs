using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.Interfaces.Service;

namespace MISA.Salary.Fresher.API.Controllers
{
    /// <summary>
    /// Controller cho hệ thống thành phần lương
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PaSalaryCompositionSystemsController : ControllerBase
    {
        IPaSalaryCompositionSystemService _paSalaryCompositionSystemService;
        public PaSalaryCompositionSystemsController(IPaSalaryCompositionSystemService paSalaryCompositionSystemService)
        {
            _paSalaryCompositionSystemService = paSalaryCompositionSystemService;
        }
        /// <summary>
        /// Phương thức lấy tất cả hệ thống thành phần lương GETALL
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var paSalaryCompositionSystems = await _paSalaryCompositionSystemService.GetAll();
            if (paSalaryCompositionSystems != null && paSalaryCompositionSystems.Count() > 0)
            {
                return StatusCode(200, paSalaryCompositionSystems);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không có hệ thống thành phần lương nào trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Phương thức lấy hệ thống thành phần lương theo Id
        /// </summary>
        /// <param name="salary_composition_system_id"></param>
        /// <returns></returns>
        [HttpGet("{salary_composition_system_id}")]
        public async Task<IActionResult> GetById(Guid salary_composition_system_id)
        {
            var paSalaryCompositionSystem = await _paSalaryCompositionSystemService.GetById(salary_composition_system_id);
            if (paSalaryCompositionSystem != null)
            {
                return StatusCode(200, paSalaryCompositionSystem);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "H�� thống thành phần lương không tồn tại trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Phương thức thêm mới hệ thống thành phần lương POST
        /// </summary>
        /// <param name="paSalaryCompositionSystem"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Core.Entities.PaSalaryCompositionSystem paSalaryCompositionSystem)
        {
            try
            {
                var affectedRows = await _paSalaryCompositionSystemService.Add(paSalaryCompositionSystem);
                if (affectedRows > 0)
                {
                    return StatusCode(201, affectedRows);
                }
                return StatusCode(500, new
                {
                    DevMsg = "Thêm mới không thành công do lỗi hệ thống.",
                    UserMsg = "Không thể thêm mới bản ghi.",
                    errorCode = "500",
                    moreInfo = "https://misa.com.vn"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Dữ liệu không hợp lệ.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Phương thức cập nhật hệ thống thành phần lương PUT
        /// </summary>
        /// <param name="salary_composition_system_id"></param>
        /// <param name="paSalaryCompositionSystem"></param>
        /// <returns></returns>
        [HttpPut("{salary_composition_system_id}")]
        public async Task<IActionResult> Put(Guid salary_composition_system_id, [FromBody] Core.Entities.PaSalaryCompositionSystem paSalaryCompositionSystem)
        {
            try
            {
                var existing = await _paSalaryCompositionSystemService.GetById(salary_composition_system_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Cập nhật không thành công!",
                        UserMsg = "Hệ thống thành phần lương không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }
                var affectedRows = await _paSalaryCompositionSystemService.Update(salary_composition_system_id, paSalaryCompositionSystem);
                if (affectedRows > 0)
                {
                    return StatusCode(200, affectedRows);
                }
                return StatusCode(500, new
                {
                    DevMsg = "Cập nhật không thành công do lỗi hệ thống.",
                    UserMsg = "Không thể cập nhật bản ghi.",
                    errorCode = "500",
                    moreInfo = "https://misa.com.vn"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Dữ liệu không hợp lệ.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Phương thức xóa hệ thống thành phần lương DELETE
        /// </summary>
        /// <param name="salary_composition_system_id"></param>
        /// <returns></returns>
        [HttpDelete("{salary_composition_system_id}")]
        public async Task<IActionResult> Delete(Guid salary_composition_system_id)
        {
            try
            {
                var existing = await _paSalaryCompositionSystemService.GetById(salary_composition_system_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Xóa không thành công!",
                        UserMsg = "Hệ thống thành phần lương không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }
                var affectedRows = await _paSalaryCompositionSystemService.Delete(salary_composition_system_id);
                if (affectedRows > 0)
                {
                    return StatusCode(200, affectedRows);
                }
                return StatusCode(500, new
                {
                    DevMsg = "Xóa không thành công do lỗi hệ thống.",
                    UserMsg = "Không thể xóa bản ghi.",
                    errorCode = "500",
                    moreInfo = "https://misa.com.vn"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Dữ liệu không hợp lệ.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }
    }
}
