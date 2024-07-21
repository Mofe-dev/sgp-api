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

		public async Task<List<PurchaseOrder>> SearchPurchaseOrdersAsync(SearchPurchaseOrderDto searchDto)
		{
			var query = _context.PurchaseOrders.AsQueryable();

			var filters = new List<Expression<Func<PurchaseOrder, bool>>>();

			if (searchDto.PurchaseDate.HasValue)
			{                
                filters.Add(po => po.PurchaseDate == searchDto.PurchaseDate);
            }

			foreach (var filter in filters)
			{
				query = query.Where(filter);
			}

			return await query.ToListAsync();
		}
	}
}

