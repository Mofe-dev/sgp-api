using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.DTO;
using sgp_api.Models;
using sgp_api.Services;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProviderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ProviderServices _providerServices;
        private readonly ILogger<ProviderController> _logger;

        public ProviderController(ApplicationDbContext context, ProviderServices providerServices, ILogger<ProviderController> logger)
        {
            _context = context;
            _logger = logger;
            _providerServices = providerServices;
        }

        // Endpoint para validar si el email existe
        [HttpGet("validateEmail")]
        public async Task<IActionResult> ValidateEmail(string email)
        {
            // Verificar si el email ya está registrado
            var emailExists = await _context.Providers.AnyAsync(p => p.Email == email);
            if (emailExists)
            {
                return Ok(new { exist = true });
            }

            return Ok(new { exist = false });
        }

        [Route("Search")]
        [HttpPost]
        public async Task<ActionResult<IEnumerable<Provider>>> SearchProviders([FromBody] SearchProviderDto searchDto)
        {
            var providers = await _providerServices.SearchProvidersAsync(searchDto);

            return Ok(providers);

        }

        // GET: api/First
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Provider>>> Get()
        {
            _logger.LogInformation("Executing Get() method");
            var providers = await _context.Providers.OrderBy(p => p.ProviderName).ToListAsync();
            _logger.LogInformation($"Number of providers retrieved: {providers.Count}");
            return providers;
        }

        // GET: api/First/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Provider>> GetProvider(int id)
        {
            _logger.LogInformation($"Executing GetProvider() method with id={id}");
            var provider = await _context.Providers.FindAsync(id);

            if (provider == null)
            {
                _logger.LogWarning($"Provider with id={id} not found");
                return NotFound();
            }

            return provider;
        }

        
        

        // POST: api/First
        [HttpPost]
        public async Task<ActionResult<Provider>> PostProvider(Provider provider)
        {
            _logger.LogInformation("Executing PostProvider() method");
            _context.Providers.Add(provider);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Provider created with id={provider.ProviderId}");
            return CreatedAtAction(nameof(GetProvider), new { id = provider.ProviderId }, provider);
        }

        // PUT: api/First/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProvider(int id, Provider provider)
        {
            if (id != provider.ProviderId)
            {
                _logger.LogWarning("Provider id mismatch");
                return BadRequest();
            }

            _logger.LogInformation($"Executing PutProvider() method with id={id}");
            _context.Entry(provider).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProviderExists(id))
                {
                    _logger.LogWarning($"Provider with id={id} not found during update");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            _logger.LogInformation($"Provider with id={id} updated successfully");

            // Retrieve the updated provider
            var updatedProvider = await _context.Providers.FindAsync(id);

            return Ok(updatedProvider);
        }

        // DELETE: api/First/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProvider(int id)
        {
            _logger.LogInformation($"Executing DeleteProvider() method with id={id}");
            var provider = await _context.Providers.FindAsync(id);
            if (provider == null)
            {
                _logger.LogWarning($"Provider with id={id} not found");
                return NotFound();
            }

            // Set the Active field to false
            provider.Active = false;
            _context.Entry(provider).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Provider with id={id} deleted successfully");

            // Retrieve the updated provider
            var updatedProvider = await _context.Providers.FindAsync(id);

            return Ok(updatedProvider);
        }


        #region provider products

        [HttpGet("{id}/Products")]
        public async Task<IActionResult> GetProviderWithProducts(int id)
        {
            var providerWithProducts = await _providerServices.GetProviderWithProductsAsync(id);
            if (providerWithProducts == null)
            {
                return NotFound();
            }
            return Ok(providerWithProducts);
        }

        [HttpPost("{id}/Products")]
        public async Task<ActionResult> PostProviderProducts(int id, [FromBody] ProviderProductRequestDto request)
        {
            _logger.LogInformation("Executing PostProviderProducts() method");

            // Validar que el providerId en la URL coincida con el del cuerpo de la solicitud
            if (id != request.ProviderId)
            {
                return BadRequest("Provider ID mismatch.");
            }

            var result = await _providerServices.AddProviderProductsAsync(request);

            if (!result)
            {
                return NotFound($"Provider with ID {request.ProviderId} not found.");
            }

            _logger.LogInformation($"PostProviderProducts created for providerId={request.ProviderId}");

            return CreatedAtAction(nameof(GetProvider), new { id = request.ProviderId }, request);
        }

        [HttpDelete("{id}/Products")]
        public async Task<ActionResult> DeleteProviderProducts(int id, [FromBody] ProviderProductRequestDto request)
        {
            _logger.LogInformation("Executing DeleteProviderProducts() method");

            // Validar que el providerId en la URL coincida con el del cuerpo de la solicitud
            if (id != request.ProviderId)
            {
                return BadRequest("Provider ID mismatch.");
            }

            var result = await _providerServices.DeleteProviderProductsAsync(request);

            if (!result)
            {
                return NotFound($"Provider with ID {request.ProviderId} not found.");
            }

            _logger.LogInformation($"Products delete successfully");

            return NoContent(); // Retorna 204 No Content indicando que la eliminación fue exitosa
        }

        [HttpPut("{id}/Products")]
        public async Task<ActionResult> UpdateProviderProducts(int id, [FromBody] ProviderProductRequestDto request)
        {
            _logger.LogInformation("Executing UpdateProviderProducts() method");

            // Validar que el providerId en la URL coincida con el del cuerpo de la solicitud
            if (id != request.ProviderId)
            {
                return BadRequest("Provider ID mismatch.");
            }

            var result = await _providerServices.UpdateProviderProductsAsync(request);

            if (!result)
            {
                return NotFound($"Provider with ID {request.ProviderId} not found.");
            }

            _logger.LogInformation($"Products updated successfully");

            return NoContent(); // Retorna 204 No Content indicando que la eliminación fue exitosa
        }

        #endregion

        private bool ProviderExists(int id)
        {
            return _context.Providers.Any(e => e.ProviderId == id);
        }
    }
}

