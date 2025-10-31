using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MISA.Salary.Fresher.API.Controllers
{
    /// <summary>
    /// Lớp controller cho thành phần lương
    /// Created By: NHDUC (28/10/2025)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PaSalaryCompositionsController : ControllerBase
    {
        IPaSalaryCompositionService _paSalaryCompositionService;

        public PaSalaryCompositionsController(IPaSalaryCompositionService paSalaryCompositionService)
        {
            _paSalaryCompositionService = paSalaryCompositionService;
        }

        /// <summary>
        /// Controller lấy tất cả thành phần lương GETALL
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var paSalaryCompositions = await _paSalaryCompositionService.GetAll();
            if (paSalaryCompositions != null && paSalaryCompositions.Count() > 0)
            {
                return StatusCode(200, paSalaryCompositions);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không có thành phần lương nào trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller lấy thành phần lương theo Id GETBYID
        /// </summary>
        /// <param name="salary_composition_id"></param>
        /// <returns></returns>
        [HttpGet("{salary_composition_id}")]
        public async Task<IActionResult> GetById(Guid salary_composition_id)
        {
            var paSalaryComposition = await _paSalaryCompositionService.GetById(salary_composition_id);
            if (paSalaryComposition != null)
            {
                return StatusCode(200, paSalaryComposition);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không tìm thấy thành phần lương với Id đã cho.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller thêm mới thành phần lương POST
        /// </summary>
        /// <param name="paSalaryComposition"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PaSalaryComposition paSalaryComposition)
        {
            try
            {
                var affectedRows = await _paSalaryCompositionService.Add(paSalaryComposition);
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
        /// Controller cập nhật thành phần lương theo Id PUT
        /// </summary>
        /// <param name="salary_composition_id"></param>
        /// <param name="paSalaryComposition"></param>
        /// <returns></returns>
        [HttpPut("{salary_composition_id}")]
        public async Task<IActionResult> Put(Guid salary_composition_id, [FromBody] PaSalaryComposition paSalaryComposition)
        {
            try
            {
                // Kiểm tra tồn tại trước khi cập nhật
                var existing = await _paSalaryCompositionService.GetById(salary_composition_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Cập nhật không thành công!",
                        UserMsg = "Thành phần lương không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }
                var affectedRows = await _paSalaryCompositionService.Update(salary_composition_id, paSalaryComposition);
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
        /// Controller xóa thành phần lương theo Id DELETE
        /// </summary>
        /// <param name="salary_composition_id"></param>
        /// <returns></returns>
        [HttpDelete("{salary_composition_id}")]
        public async Task<IActionResult> Delete(Guid salary_composition_id)
        {
            try
            {
                // Kiểm tra tồn tại trước khi xóa
                var existing = await _paSalaryCompositionService.GetById(salary_composition_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Xóa không thành công!",
                        UserMsg = "Thành phần lương không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }
                var affectedRows = await _paSalaryCompositionService.Delete(salary_composition_id);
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


        /// <summary>
        /// Controller lọc thành phần lương theo trạng thái
        /// </summary>
        /// <returns></returns>
        [HttpGet("isActive")]
        public async Task<IActionResult> FilterByStatus([FromQuery] bool isActive)
        {
            var data = await _paSalaryCompositionService.FilterByStatusAsync(isActive);
            if (data != null && data.Count() > 0)
            {
                return StatusCode(200, data);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không có thành phần lương nào trong hệ thống với trạng thái đã cho.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller lấy danh sách nguồn giá trị của thành phần lương
        /// </summary>
        /// <returns></returns>
        [HttpGet("value-sources")]
        public async Task<IActionResult> GetValueSources()
        {
            var data = await _paSalaryCompositionService.GetValueSourcesAsync();
            if (data != null && data.Count() > 0)
            {
                return StatusCode(200, data);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không có nguồn giá trị nào trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller phân trang, lọc, sắp xếp thành phần lương
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyword"></param>
        /// <param name="isActive"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDesc"></param>
        /// <returns></returns>
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 15,
            [FromQuery] string? keyword = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] string? sortBy = null,   // truyền theo tên property, ví dụ: SalaryCompositionCode
            [FromQuery] bool sortDesc = false)
        {
            var result = await _paSalaryCompositionService.GetPagedAsync(pageNumber, pageSize, keyword, isActive, sortBy, sortDesc);
            // UI có thể hiển thị dải: result.StartRecord - result.EndRecord
            return StatusCode(200, result);
        }
    }
}
