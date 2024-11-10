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
        public List<InvoiceFileDto?> Files { get; set; } = new List<InvoiceFileDto?>();
    }

    public class InvoiceFileDto
    {
        public int InvoiceFileId { get; set; } // Identificador único del archivo
        public int InvoiceId { get; set; } 
        public string FileUrl { get; set; } // URL del archivo en Blob Storage
        public string FileName { get; set; } // Nombre del archivo original
        public string FileType { get; set; } // Tipo de archivo, como "application/pdf" o "image/jpeg"
        public DateTime UploadDate { get; set; } // Fecha en la que se subió el archivo
    }

    public class CreateInvoiceDto
    {
        public string InvoiceNumber { get; set; }
        public int PurchaseOrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? Notes { get; set; }
        public List<IFormFile?> Files { get; set; } = new List<IFormFile?>();
    }

    public class UpdateInvoiceFilesDto
    {
        public int InvoiceId { get; set; }
        public List<IFormFile?> NewFiles { get; set; } = new List<IFormFile?>();
    }

    public class MonthlyInvoiceSummaryDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalBalance { get; set; }
    }



}

