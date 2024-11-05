using System;
namespace sgp_api.DTO
{
	public class SearchInvoiceDto
	{
        public DateTime? InvoiceDate { get; set; }
        public int? StatusId { get; set; }
        public string? InvoiceNumber { get; set; }
        public int? PurchaseOrderId { get; set; }
    }

    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
        public int? StatusId { get; set; }
        public string? Notes { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? OrderNumber { get; set; }
        public string? StatusName { get; set; }
    }

    public class CreateInvoiceDto
    {
        public int PurchaseOrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? Notes { get; set; }
        public List<IFormFile?> Files { get; set; } = new List<IFormFile?>();
    }


}

