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
        public int? UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal? TotalPrice { get; set; } // Nueva propiedad para el total
        public List<string?> Productimages { get; set; } 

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

    public class PurchaseOrderDetailsDto
    {
        public string OrderNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Notes { get; set; }
        public bool? Approved { get; set; }
        public decimal Subtotal { get; set; } // Nuevo campo para el subtotal
        public decimal Tax { get; set; } // Nuevo campo para el impuesto
        public decimal TotalAmount { get; set; } // Total con el 7% de impuesto
        public decimal Balance { get; set; }
        public bool? IsFullyPaid { get; set; }
        public string ProviderName { get; set; }
        public string ProviderRuc { get; set; }
        // Cambiar la propiedad Products a una lista de PurchaseOrderProductDto
        public List<PurchaseOrderProductDto> Products { get; set; }
    }





}

