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
