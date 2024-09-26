using System;
using sgp_api.Models;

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
        public string? Status { get; set; }
        public int? ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public bool? Approved { get; set; }
        public List<PurchaseOrderProductDto> PurchaseOrderProducts { get; set; } = new List<PurchaseOrderProductDto>();
    }

    public class PurchaseOrderProductDto
    {
        public int ProviderProductId { get; set; }
        public int Quantity { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public List<string> Productimages { get; set; } = new List<string>(); // Lista de URLs de las imágenes

    }

    public class PurchaseOrderDto
    {
        public int PurchaseOrderId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Amount { get; set; }
        public int? ProviderId { get; set; }
        public string? Notes { get; set; }
        public bool? Approved { get; set; }
        // Nueva propiedad para almacenar los productos comprados
        public List<PurchaseProductDto> Products { get; set; }
        public List<PurchaseOrderProductDto?> PurchaseOrderProducts { get; set; }

    }

    public class PurchaseProductDto
    {
        public int ProviderProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string UnitName { get; set; }
    }

    

   

}

