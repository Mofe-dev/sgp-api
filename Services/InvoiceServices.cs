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

        public async Task<List<InvoiceDto>> SearchInvoiceAsync(SearchInvoiceDto searchDto)
        {
            var query = _context.Invoices
                .Include(i => i.PurchaseOrder)
                .Include(i => i.Status)
                .AsQueryable();

            var filters = new List<Expression<Func<Invoice, bool>>>();

            if (searchDto.InvoiceDate.HasValue)
            {
                filters.Add(po => po.InvoiceDate == searchDto.InvoiceDate);
            }

            if (searchDto.PurchaseOrderId.HasValue)
            {
                filters.Add(po => po.PurchaseOrderId == searchDto.PurchaseOrderId);
            }

            if (searchDto.StatusId.HasValue)
            {
                filters.Add(po => po.StatusId == searchDto.StatusId);
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            // Ordenar por PurchaseOrderId y luego por InvoiceDate ascendente
            query = query.OrderBy(i => i.PurchaseOrderId).ThenBy(i => i.InvoiceDate);


            return await query.Select(i => new InvoiceDto
            {
                InvoiceId = i.InvoiceId ?? 0,
                PurchaseOrderId = i.PurchaseOrderId,
                InvoiceDate = i.InvoiceDate,
                OrderAmount = i.PurchaseOrder.Amount,
                Amount = i.Amount,
                Balance = i.Balance,
                StatusId = i.StatusId,
                Notes = i.Notes,
                InvoiceNumber = i.InvoiceNumber,
                OrderNumber = i.PurchaseOrder != null ? i.PurchaseOrder.OrderNumber : null,
                StatusName = i.Status != null ? i.Status.StatusName : null


            }).ToListAsync();
        }
    }
}

