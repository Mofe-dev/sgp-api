using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using sgp_api.Controllers;

namespace sgp_api.Services
{
	public class PurchaseService
	{
		private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchaseService> _logger;

        public PurchaseService(ApplicationDbContext context, ILogger<PurchaseService> logger)
		{
			_context = context;
			_logger = logger;
		}

		public async Task<List<PurchaseDto>> SearchPurchaseOrdersAsync(SearchPurchaseOrderDto searchDto)
		{
			var query = _context.PurchaseOrders
				.Include(i => i.Provider)
                .Include(i => i.Status)
                .AsQueryable();

			var filters = new List<Expression<Func<PurchaseOrder, bool>>>();

			if (searchDto.PurchaseDate.HasValue)
			{                
                filters.Add(po => po.PurchaseDate.Value.Date == searchDto.PurchaseDate.Value.Date);
            }

            // Filtro por statusId
            if (searchDto.StatusId.HasValue)
            {
                filters.Add(po => po.StatusId == searchDto.StatusId.Value);
            }

            // Filtro por providerName usando Contains para búsqueda parcial
            if (!string.IsNullOrEmpty(searchDto.ProviderName))
            {
                filters.Add(po => po.Provider != null && po.Provider.ProviderName.ToLower().Contains(searchDto.ProviderName.ToLower()));
            }

            foreach (var filter in filters)
			{
				query = query.Where(filter);
			}

            _logger.LogInformation($"Final Query: {query.ToQueryString()}");

            return await query.Select(i => new PurchaseDto
			{
				PurchaseOrderId = i.PurchaseOrderId,
				OrderNumber = i.OrderNumber,
				PurchaseDate = i.PurchaseDate,
				Amount = i.Amount,
				StatusId = i.StatusId,
				StatusName = i.Status != null ? i.Status.StatusName : null,
				ProviderId = i.ProviderId,
				ProviderName = i.Provider != null ? i.Provider.ProviderName : null,
				Notes = i.Notes,
				Approved = i.Approved


            }).ToListAsync();
		}
	}
}

