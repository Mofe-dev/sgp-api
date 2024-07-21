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



    }
}

