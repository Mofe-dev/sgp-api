using System;
namespace sgp_api.DTO
{
	public class SearchPurchaseOrderDto
	{
		public DateTime? PurchaseDate { get; set; }
		public int? StatusId { get; set; }
		public int? ProviderId { get; set; }
        public string? ProviderName { get; set; }

    }
    public class PurchaseDto
    {
        public int? PurchaseOrderId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Amount { get; set; }
        public int? StatusId { get; set; }
        public string? Notes { get; set; }
        public string? OrderNumber { get; set; }
        public string? StatusName { get; set; }
        public int? ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public bool? Approved { get; set; }
    }


    public class PurchaseOrderDto
    {
        public int PurchaseOrderId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Amount { get; set; }
        public int? ProviderId { get; set; }
        public string? Notes { get; set; }
        public bool? Approved { get; set; }
        public List<PurchaseOrderProductDto> PurchaseOrderProducts { get; set; }
    }

    public class PurchaseOrderProductDto
    {
        public int ProviderProductId { get; set; }
        public int Quantity { get; set; }
    }

}

