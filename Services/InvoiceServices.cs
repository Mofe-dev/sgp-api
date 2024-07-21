using System;
using sgp_api.DTO;
using sgp_api.Models;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace sgp_api.Services
{
	public class InvoiceServices
	{
        private readonly ApplicationDbContext _context;
        public InvoiceServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> SearchInvoiceAsync(SearchInvoiceDto searchDto)
        {
            var query = _context.Invoices.AsQueryable();

            var filters = new List<Expression<Func<Invoice, bool>>>();

            if (searchDto.InvoiceDate.HasValue)
            {
                filters.Add(po => po.InvoiceDate == searchDto.InvoiceDate);
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            return await query.ToListAsync();
        }
    }
}

