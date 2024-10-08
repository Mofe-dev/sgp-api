using Microsoft.AspNetCore.Mvc;
using sgp_api.Services;
using Microsoft.Graph.Models;


namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IGraphService _graphService;

        public RolesController(IGraphService graphService)
        {
            _graphService = graphService;
        }

        [HttpGet("getAppRoles")]
        public async Task<ActionResult<List<AppRole>>> GetAppRoles()
        {
            try
            {
                var roles = await _graphService.GetRolesAsync();
                if (roles == null || roles.Count == 0)
                {
                    return NotFound("No roles found.");
                }
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving roles: {ex.Message}");
            }
        }
    }
}
