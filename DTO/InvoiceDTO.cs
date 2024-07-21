using System;
namespace sgp_api.DTO
{
	public class SearchInvoiceDto
	{
        public DateTime? InvoiceDate { get; set; }
        public int? StatusId { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}

