using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sgp_api.Models;

[Table("InvoiceStatus", Schema = "sgp")]
public partial class InvoiceStatus
{
    [Key]
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
