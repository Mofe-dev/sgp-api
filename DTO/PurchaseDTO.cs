using System;
namespace sgp_api.DTO
{
	public class SearchPurchaseOrderDto
	{
		public DateTime? PurchaseDate { get; set; }
		public int? StatusId { get; set; }
		public int? ProviderId { get; set; }

    }
}

