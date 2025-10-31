using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.Interfaces.Service;
using MySqlConnector;
using MISA.Salary.Fresher.Core.Entities;
using MISA.Salary.Fresher.Core.Interfaces.Service;

namespace MISA.Salary.Fresher.API.Controllers
{
    /// <summary>
    /// Controller cho đơn vị công tác
    /// CreatedBy: NHDUC (28/10/2025)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PaOrganizationsController : ControllerBase
    {
        IPaOrganizationService _paOrganizationService;
        public PaOrganizationsController(IPaOrganizationService paOrganizationService)
        {
            _paOrganizationService = paOrganizationService;
        }

        /// <summary>
        /// Controller lấy tất cả đơn vị công tác
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var paOrganizations = await _paOrganizationService.GetAll();
            if (paOrganizations != null && paOrganizations.Count() > 0)
            {
                return StatusCode(200, paOrganizations);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Không có đơn vị công tác nào trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller lấy đơn vị công tác theo Id
        /// </summary>
        /// <param name="organization_id"></param>
        /// <returns></returns>
        [HttpGet("{organization_id}")]
        public async Task<IActionResult> GetById(Guid organization_id)
        {
            var paOrganization = await _paOrganizationService.GetById(organization_id);
            if (paOrganization != null)
            {
                return StatusCode(200, paOrganization);
            }
            else
            {
                return NotFound(new
                {
                    DevMsg = "Không tìm thấy dữ liệu!",
                    UserMsg = "Đơn vị công tác không tồn tại trong hệ thống.",
                    errorCode = "404",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller thêm mới đơn vị công tác
        /// </summary>
        /// <param name="paOrganization"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PaOrganization paOrganization)
        {
            var res = await _paOrganizationService.Add(paOrganization);
            if (res > 0)
            {
                return StatusCode(201, res);
            }
            else
            {
                return BadRequest(new
                {
                    DevMsg = "Thêm mới không thành công!",
                    UserMsg = "Dữ liệu đầu vào không hợp lệ.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller cập nhật đơn vị công tác theo Id
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPut("{organization_id}")]
        public async Task<IActionResult> Update(Guid organization_id, [FromBody] PaOrganization entity)
        {
            try
            {
                // Kiểm tra dữ liệu có tồn tại trong DB chưa
                var existing = await _paOrganizationService.GetById(organization_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Cập nhật không thành công!",
                        UserMsg = "Tổ chức không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }

                //Gọi service để cập nhật
                var affectedRows = await _paOrganizationService.Update(organization_id, entity);

                //Kiểm tra kết quả
                if (affectedRows > 0)
                {
                    return StatusCode(200, affectedRows);
                }

                // Nếu không cập nhật được (vẫn có bản ghi tồn tại)
                return StatusCode(500, new
                {
                    DevMsg = "Cập nhật thất bại do lỗi hệ thống hoặc không có thay đổi dữ liệu.",
                    UserMsg = "Không thể cập nhật bản ghi.",
                    errorCode = "500",
                    moreInfo = "https://misa.com.vn"
                });
            }
            catch (Exception ex)
            {
                // Xử lý lỗi ngoại lệ (ví dụ dữ liệu không hợp lệ)
                return BadRequest(new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Dữ liệu đầu vào không hợp lệ hoặc hệ thống gặp sự cố.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller xóa đơn vị công tác theo Id
        /// </summary>
        /// <param name="organization_id"></param>
        /// <returns></returns>
        [HttpDelete("{organization_id}")]
        public async Task<IActionResult> Delete(Guid organization_id)
        {
            try
            {
                // Kiểm tra tồn tại trước khi xóa
                var existing = await _paOrganizationService.GetById(organization_id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        DevMsg = "Xóa không thành công!",
                        UserMsg = "Đơn vị công tác không tồn tại trong hệ thống.",
                        errorCode = "404",
                        moreInfo = "https://misa.com.vn"
                    });
                }

                var affectedRows = await _paOrganizationService.Delete(organization_id);
                if (affectedRows > 0)
                {
                    return StatusCode(200, affectedRows);
                }

                // Không xóa được nhưng cũng không ném exception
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
                // Trả về thông điệp lỗi chi tiết (ví dụ: "Không tìm thấy trường Id kiểu Guid trong entity PaOrganization.")
                return BadRequest(new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Không thể xóa do dữ liệu không hợp lệ.",
                    errorCode = "400",
                    moreInfo = "https://misa.com.vn"
                });
            }
        }

        /// <summary>
        /// Controller phân trang, lọc, sắp xếp đơn vị công tác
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
            [FromQuery] string? sortBy = null,   // ví dụ: OrganizationCode | OrganizationName
            [FromQuery] bool sortDesc = false)
        {
            var result = await _paOrganizationService.GetPagedAsync(pageNumber, pageSize, keyword, isActive, sortBy, sortDesc);
            return Ok(result);
        }
    }
}
