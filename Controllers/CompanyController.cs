using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController: ControllerBase
	{
        private readonly ApplicationDbContext _context;

        public CompanyController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Detail")]
        public async Task<ActionResult<Company>> GetCompanyDetail()
        {
            try
            {
                var detail = await _context.Companies.FirstOrDefaultAsync();

                // Retornar el detalle como null si no existe ningún registro
                return Ok(new { detail = detail ?? null });
            }
            catch (Exception ex)
            {
                // Manejo de errores generales
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}

