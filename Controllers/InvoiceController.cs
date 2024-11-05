using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using sgp_api.Models;
using sgp_api.Services;
using sgp_api.DTO;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController: ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly InvoiceServices _invoiceService;
		public InvoiceController(ApplicationDbContext context, InvoiceServices invoiceService)
		{
			_context = context;
			_invoiceService = invoiceService;
		}

		[Route("InvoiceStatus")]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<InvoiceStatus>>> GetInvoiceStatus()
		{
			var invoiceStatus = await _context.InvoiceStatuses.ToListAsync();
			return invoiceStatus;
		}

        [Route("Search")]
        [HttpPost]
        public async Task<ActionResult<IEnumerable<Invoice>>> SearchInvoices([FromBody]  SearchInvoiceDto searchDto)
        {
            var invoices = await _invoiceService.SearchInvoiceAsync(searchDto);

            return Ok(invoices);

        }

        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> CreateInvoice(CreateInvoiceDto invoiceDto)
        {
            // Paso 1: Validar que la orden de compra exista
            var order = await _context.PurchaseOrders
                .FirstOrDefaultAsync(o => o.PurchaseOrderId == invoiceDto.PurchaseOrderId);

            if (order == null)
            {
                return NotFound($"Order with ID {invoiceDto.PurchaseOrderId} not found.");
            }

            // Calcular el balance actual de la orden basado en las facturas ya existentes
            var currentBalance = order.Amount - order.Invoices.Sum(i => i.Amount);

            // Paso 2: Calcular el nuevo balance tras agregar la nueva factura
            var newBalance = currentBalance - invoiceDto.Amount;

            if (newBalance < 0)
            {
                return BadRequest("El monto de la factura no puede exceder el monto total de la orden.");
            }

            // Paso 3: Determinar el estado de la factura basado en el balance
            int statusId;
            if (newBalance == 0)
            {
                statusId = 1; // Pagado
            }
            else
            {
                statusId = 3; // Abonado
            }

            // Crear la nueva factura con los datos proporcionados
            var invoice = new Invoice
            {
                PurchaseOrderId = invoiceDto.PurchaseOrderId,
                Amount = invoiceDto.Amount,
                Balance = newBalance,
                InvoiceDate = invoiceDto.InvoiceDate ?? DateTime.Now,
                Notes = invoiceDto.Notes,
                StatusId = statusId
            };

            // Generar el número de factura de forma similar a la orden de compra
            // Ejemplo de formato: AÑO + MES + SECUENCIA
            var currentYear = DateTime.Now.Year;
            var currentMonth = DateTime.Now.Month.ToString("D2");
            var sequence = await _context.Invoices.CountAsync() + 1; // Incremental
            invoice.InvoiceNumber = $"INV-{currentYear}{currentMonth}-{sequence:D4}";

            // Agregar la factura al contexto
            _context.Invoices.Add(invoice);

            // Actualizar el balance de la orden y guardar cambios
            
            await _context.SaveChangesAsync();

            // Mapear el resultado a un DTO para la respuesta
            var invoiceDtoResult = new InvoiceDto
            {
                InvoiceId = invoice.InvoiceId ?? 0,
                InvoiceNumber = invoice.InvoiceNumber,
                PurchaseOrderId = invoice.PurchaseOrderId,
                Amount = invoice.Amount,
                Balance = invoice.Balance,
                InvoiceDate = invoice.InvoiceDate,
                StatusId = invoice.StatusId,
                Notes = invoice.Notes
            };

            return Ok(invoiceDtoResult);
        }



    }
}

