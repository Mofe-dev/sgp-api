using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessController: ControllerBase
	{
		private readonly ApplicationDbContext _context;

		public AccessController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		[Route("GetRoles")]
		public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
		{
			var roles = await _context.Roles.ToListAsync();

			return roles;
		}

        [HttpGet]
		[Route("GetPermissions")]
        public async Task<ActionResult<IEnumerable<Permission>>> GetPermissions()
        {
            var permissions = await _context.Permissions.ToListAsync();

            return permissions;
        }
    }
}

