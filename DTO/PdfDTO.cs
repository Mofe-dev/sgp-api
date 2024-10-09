using sgp_api.Models;

namespace sgp_api.DTO
{
	public class PdfOrderDetailDto
	{
        #region Order detail
        public required string OrderNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ITBMS { get; set; }
        public decimal Total { get; set; }
        public required List<PurchaseOrderProductDetailDto> Products { get; set; }

        public required string Notes { get; set; } // Especifica donde se entregará el producto

        #endregion

        #region Provider Info

        public required string ProviderName { get; set; }
        public required string ProviderEmail { get; set; }
        public required string ProviderAddress { get; set; }
        public required string ProviderPhone { get; set; }
        public required string Ruc { get; set; }

        #endregion

        #region Company info
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }

        #endregion





    }

    public class PurchaseOrderProductDetailDto
    {
        public required string ProductName { get; set; }
        public required string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public required string UnitName { get; set; }
        public decimal TotalPrice { get; set; }
    }
}

