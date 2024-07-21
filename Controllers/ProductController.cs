using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;
using sgp_api.DTO;
using sgp_api.Services;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;
        private readonly ProductService _productService;

        public ProductController(ApplicationDbContext context, ILogger<ProductController> logger, ProductService productService)
        {
            _context = context;
            _logger = logger;
            _productService = productService;
        }

        // GET: api/First
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Get()
        {
            _logger.LogInformation("Executing Get() method");
            var products = await _productService.GetProductsAsync();
            _logger.LogInformation($"Number of products retrieved: {products.Count}");
            return products;
        }

        [Route("MeasurementUnits")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeasurementUnit>>> GetMeasurementUnits()
        {
            var mUnits = await _context.MeasurementUnits.ToListAsync();
            return mUnits;
        }

        // GET: api/First/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            _logger.LogInformation($"Executing GetProduct() method with id={id}");
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                _logger.LogWarning($"Product with id={id} not found");
                return NotFound();
            }

            return product;
        }

        // POST: api/First
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _logger.LogInformation("Executing PostProduct() method");
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Product created with id={product.ProductId}");
            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
        }

        // PUT: api/First/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.ProductId)
            {
                _logger.LogWarning("Product id mismatch");
                return BadRequest();
            }

            _logger.LogInformation($"Executing PutProduct() method with id={id}");
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    _logger.LogWarning($"Product with id={id} not found during update");
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            _logger.LogInformation($"Product with id={id} updated successfully");

            // Retrieve the updated provider
            var updatedProduct = await _context.Products.FindAsync(id);

            return Ok(updatedProduct);
        }

        // DELETE: api/First/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            _logger.LogInformation($"Executing DeleteProduct() method with id={id}");
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                _logger.LogWarning($"Product with id={id} not found");
                return NotFound();
            }

            // Set the Active field to false
            product.Active = false;
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Product with id={id} deleted successfully");

            // Retrieve the updated provider
            var updatedProduct = await _context.Products.FindAsync(id);

            return Ok(updatedProduct);
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}

