using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Invoice
{
    public int? InvoiceId { get; set; }

    public int PurchaseOrderId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public decimal Amount { get; set; }

    public decimal Balance { get; set; }

    public int? StatusId { get; set; }

    public string? Notes { get; set; }

    public string? InvoiceNumber { get; set; } = null!;

    public virtual PurchaseOrder? PurchaseOrder { get; set; }

    public virtual InvoiceStatus? Status { get; set; }
}

public class InvoiceFile
{
    public int InvoiceFileId { get; set; }
    public int InvoiceId { get; set; }
    public required string FileUrl { get; set; }
    public required string FileType { get; set; }
    public required string FileName { get; set; }
    public DateTime UploadDate { get; set; } = DateTime.Now;

    public Invoice? Invoice { get; set; } // Relación con la tabla de Invoices
}
