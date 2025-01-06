using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;
using sgp_api.DTO;
using sgp_api.Services;
using Microsoft.Graph.Models;
using Microsoft.AspNetCore.Authorization;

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

        /// Endpoint para eliminar imágenes huérfanas de productos que ya no existen en la base de datos.
        [HttpDelete("cleanup-product-images")]
        public async Task<IActionResult> CleanupProductImages([FromQuery] bool simulateOnly = false)
        {
            try
            {
                // 🔹 Obtener los IDs de productos existentes en la base de datos
                var existingProductIds = _context.Products
                    .Select(p => p.ProductId.ToString())
                    .ToHashSet();
                var deletedFolders = await _blobService.CleanupUnusedProductImagesAsync(existingProductIds, simulateOnly);

                return Ok(new
                {
                    message = simulateOnly
                        ? "Modo simulación: Se listarían las carpetas a eliminar."
                        : "Proceso de limpieza completado exitosamente.",
                    deletedFolders
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error en la limpieza de imágenes.", error = ex.Message });
            }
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
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            _logger.LogInformation($"Executing GetProduct() method with id={id}");

            var product = await _context.Products
                .Include(p => p.Productimages)  // Incluye las imágenes relacionadas
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Active = p.Active,
                    ImageUrls = p.Productimages.Select(img => img.Imageurl).ToList()
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                _logger.LogWarning($"Product with id={id} not found");
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/First
        [HttpPost]
        public async Task<ActionResult<ProductDto>> PostProduct([FromForm] CreateProductDto productDto)
        {
            _logger.LogInformation("Received product creation request: {@productDto}", productDto);

            if (string.IsNullOrEmpty(productDto.ProductName))
            {
                _logger.LogWarning("ProductName is missing");
                return BadRequest("The ProductName field is required.");
            }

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
        public async Task<IActionResult> PutProduct(int id, [FromForm] UpdateProductDto productDto)
        {
            var product = await _context.Products
                                        .Include(p => p.Productimages)
                                        .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            // Actualizar los campos del producto
            product.ProductName = productDto.ProductName;
            product.Description = productDto.Description;
            product.Active = productDto.Active;

            // Manejar las imágenes
            List<string> imageUrls = new List<string>();

            // Eliminar imágenes si es necesario (si se pasaron imágenes a eliminar)
            if (productDto.ImagesToRemove != null && productDto.ImagesToRemove.Count > 0)
            {
                foreach (var imageUrl in productDto.ImagesToRemove)
                {
                    var productImage = product.Productimages.FirstOrDefault(pi => pi.Imageurl == imageUrl);
                    if (productImage != null)
                    {
                        // Remover la imagen del Blob Storage
                        await _blobService.DeleteBlobAsync(imageUrl, "product-images", product.ProductId.ToString());

                        // Remover la imagen de la base de datos
                        _context.Productimages.Remove(productImage);
                    }
                }
            }

            // Agregar nuevas imágenes (si se pasaron nuevas imágenes)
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
            }

            // Guardar cambios en la base de datos
            await _context.SaveChangesAsync();

            // Preparar el objeto DTO para la respuesta
            var result = new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Active = product.Active,
                ImageUrls = product.Productimages.Select(pi => pi.Imageurl).ToList()
            };

            return Ok(result);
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

