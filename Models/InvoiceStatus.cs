using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class InvoiceStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
