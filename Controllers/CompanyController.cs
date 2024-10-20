using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using sgp_api.Models;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController: ControllerBase
	{
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CompanyController> _logger;

        public CompanyController(ApplicationDbContext context, ILogger<CompanyController> logger)
        {
            _context = context;
            _logger = logger;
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

        // PUT: api/First/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompanyDetail(int id, Company company)
        {
            if (id != company.Id)
            {
                _logger.LogWarning("Company id mismatch");
                return BadRequest();
            }

            _logger.LogInformation($"Executing PutCompany() method with id={id}");
            _context.Entry(company).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanyExists(id))
                {
                    _logger.LogWarning($"Company with id={id} not found during update");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            _logger.LogInformation($"Company with id={id} updated successfully");

            // Retrieve the updated company
            var updatedCompany = await _context.Companies.FindAsync(id);

            return Ok(updatedCompany);
        }

        private bool CompanyExists(int id)
        {
            return _context.Companies.Any(e => e.Id == id);
        }

    }

    
}

