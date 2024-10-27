using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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
                                 .Select(p => new ProductDto
                                 {
                                     ProductId = p.ProductId,
                                     ProductName = p.ProductName,
                                     Description = p.Description,
									 Active = p.Active
									 
                                 })
                                 .ToListAsync();
        }


        public async Task<List<ProductDto>> SearchProductsAsync(SearchProductDto searchDto)
        {
            var query = _context.Products
                .Include(p => p.Productimages)
                .AsQueryable();

            var filters = new List<Expression<Func<Product, bool>>>();

            if (!string.IsNullOrEmpty(searchDto.SearchText))
            {
                var searchTextLower = searchDto.SearchText.ToLower();
                filters.Add(po => po.ProductName.ToLower().Contains(searchTextLower) || po.Description.ToLower().Contains(searchTextLower));
                
            }

            // Verificar si el filtro de 'Active' no es nulo
            if (searchDto.Active.HasValue)
            {
                query = query.Where(po => po.Active == searchDto.Active.Value);
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            query = query.OrderBy(p => p.ProductName);

            return await query.Select(i => new ProductDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Description = i.Description,
                Active = i.Active,
                ImageUrls = i.Productimages.Select(pi => pi.Imageurl).ToList()
                
            }).ToListAsync();
        }


    }
}

