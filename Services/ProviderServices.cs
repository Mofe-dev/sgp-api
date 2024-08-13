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

    }
}

