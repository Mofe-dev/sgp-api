
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;
using sgp_api.DTO;
using sgp_api.Services;

namespace sgp_api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PurchaseController: ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly PurchaseService _purchaseService;

		public PurchaseController(ApplicationDbContext context, PurchaseService purchaseService)
		{
			_context = context;
			_purchaseService = purchaseService;
		}

		[Route("Search")]
		[HttpPost]
		public async Task<ActionResult<IEnumerable<PurchaseOrder>>> SearchPurchaseOrders([FromBody] SearchPurchaseOrderDto searchDto)
		{
			var pOrders = await _purchaseService.SearchPurchaseOrdersAsync(searchDto);

			return Ok(pOrders);

        }

		[Route("GetPurchaseStatus")]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<PurchaseStatus>>> GetPurchaseStatus()
		{
			var pStatus = await _context.PurchaseStatuses.ToListAsync();

			return pStatus;
		}
	}
}

