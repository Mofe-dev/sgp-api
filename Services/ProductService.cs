using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;

namespace sgp_api.Services
{
	public class ProductService
	{
		private readonly ApplicationDbContext _context;

		public ProductService(ApplicationDbContext context)
		{
			_context = context;

		}

		public async Task<List<ProductDto>> GetProductsAsync()
		{
			return await  _context.Products
                                 .Include(p => p.Unit)
                                 .Select(p => new ProductDto
                                 {
                                     ProductId = p.ProductId,
                                     ProductName = p.ProductName,
                                     Description = p.Description,
                                     Price = p.Price,
                                     UnitName = p.Unit.UnitName
                                 })
                                 .ToListAsync();
        }


    }
}

