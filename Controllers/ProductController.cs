using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;
using sgp_api.DTO;
using sgp_api.Services;
using Microsoft.Graph.Models;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;
        private readonly ProductService _productService;
        private readonly BlobService _blobService;

        public ProductController(
            ApplicationDbContext context, ILogger<ProductController> logger,
            ProductService productService, BlobService blobService
            )
        {
            _context = context;
            _logger = logger;
            _productService = productService;
            _blobService = blobService;
            
        }

        [Route("Search")]
        [HttpPost]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts([FromBody] SearchProductDto searchDto)
        {
            var providers = await _productService.SearchProductsAsync(searchDto);

            return Ok(providers);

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
        public async Task<ActionResult<ProductDto>> PostProduct([FromForm] CreateProductDto productDto)
        {
            var product = new Product
            {
                ProductName = productDto.ProductName,
                Description = productDto.Description,
                Active = productDto.Active
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            List<string> imageUrls = new List<string>();

            if (productDto.Images != null && productDto.Images.Count > 0)
            {
                foreach (var image in productDto.Images)
                {
                    using (var stream = image.OpenReadStream())
                    {
                        var imageUrl = await _blobService.UploadBlobAsync(
                            stream,
                            image.FileName,
                            image.ContentType,
                            "product-images",
                            product.ProductId.ToString());

                        imageUrls.Add(imageUrl);

                        var productImage = new Productimage
                        {
                            Productid = product.ProductId,
                            Imageurl = imageUrl
                        };
                        _context.Productimages.Add(productImage);
                    }
                }

                await _context.SaveChangesAsync();
            }

            var result = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Active = product.Active,
                ImageUrls = imageUrls
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, result);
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

        //[Route("UploadImage")]
        //[HttpPost]
        //public async Task<IActionResult> UploadImage([FromForm] List<IFormFile> files)
        //{
        //    if (files == null || files.Count == 0)
        //        return BadRequest("No files selected");

        //    var uploadedUrls = new List<string>();

        //    foreach (var file in files)
        //    {
        //        if (file.Length == 0)
        //            continue;

        //        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        //        var contentType = file.ContentType;

        //        using var stream = new MemoryStream();
        //        await file.CopyToAsync(stream);
        //        stream.Position = 0;
        //        var containerName = "images";
        //        var directoryName = "products";
        //        var blobUrl = await _blobService.UploadBlobAsync(stream, fileName, contentType, containerName, directoryName);
        //        uploadedUrls.Add(blobUrl);
        //    }

        //    return Ok(new { Urls = uploadedUrls });
        //}

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}

