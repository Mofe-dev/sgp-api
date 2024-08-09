using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace sgp_api.Services
{
	public class PurchaseService
	{
		private readonly ApplicationDbContext _context;
		public PurchaseService(ApplicationDbContext context)
		{
			_context = context;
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
                filters.Add(po => po.PurchaseDate == searchDto.PurchaseDate);
            }

            // Filtro por statusId
            if (searchDto.StatusId.HasValue)
            {
                filters.Add(po => po.StatusId == searchDto.StatusId.Value);
            }

            // Filtro por providerName usando Contains para búsqueda parcial
            if (!string.IsNullOrEmpty(searchDto.ProviderName))
            {
                filters.Add(po => po.Provider != null && po.Provider.ProviderName.Contains(searchDto.ProviderName));
            }

            foreach (var filter in filters)
			{
				query = query.Where(filter);
			}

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

