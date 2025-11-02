using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.Salary.Fresher.Core.Interfaces.Service;

namespace MISA.Salary.Fresher.API.Controllers
{
    /// <summary>
    /// Controller cho cây tổ chức
    /// Created By: NHDUC (02/11/2025)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationTreesController : ControllerBase
    {
        private readonly IOrganizationTreeService _organizationTreeService;
        public OrganizationTreesController(IOrganizationTreeService organizationTreeService)
        {
            _organizationTreeService = organizationTreeService;
        }
        /// <summary>
        /// Phương thức lấy cây tổ chức
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetOrganizationTree()
        {
            var organizationTrees = await _organizationTreeService.GetOrganizationTree();
            return Ok(organizationTrees);
        }
    }
}
