using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;

namespace sgp_api.Services
{
    public class ProviderServices
    {
        private readonly ApplicationDbContext _context;
        public ProviderServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProviderDto>> SearchProvidersAsync(SearchProviderDto searchDto)
        {
            var query = _context.Providers
                .AsQueryable();

            var filters = new List<Expression<Func<Provider, bool>>>();

            if (!string.IsNullOrEmpty(searchDto.SearchText))
            {
                var searchTextLower = searchDto.SearchText.ToLower();
                filters.Add(po => po.Ruc.ToLower().Contains(searchTextLower) || po.ProviderName.ToLower().Contains(searchTextLower));
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            return await query.Select(i => new ProviderDto
            {
                ProviderId = i.ProviderId,
                ProviderName = i.ProviderName,
                Ruc = i.Ruc,
                Address = i.Address,
                Phone = i.Phone,
                Active = i.Active
            }).ToListAsync();
        }

        public async Task<ProviderWithProductsDto?> GetProviderWithProductsAsync(int providerId)
        {
            var provider = await _context.Providers
                .Include(p => p.ProviderProducts)
                    .ThenInclude(pp => pp.Product)
                .Include(p => p.ProviderProducts)
                    .ThenInclude(pp => pp.MeasurementUnit)
                .Where(p => p.ProviderId == providerId)
                .Select(p => new ProviderWithProductsDto
                {
                    ProviderId = p.ProviderId,
                    ProviderName = p.ProviderName,
                    Ruc = p.Ruc,
                    Address = p.Address,
                    Phone = p.Phone,
                    Active = p.Active,
                    Products = p.ProviderProducts.Select(r => new ProviderProductDto
                    {
                        ProductId = r.ProductId ?? 0,
                        ProductName = r.Product.ProductName,
                        Price = r.Price,
                        UnitName = r.MeasurementUnit.UnitName
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return provider;
        }

    }
}

