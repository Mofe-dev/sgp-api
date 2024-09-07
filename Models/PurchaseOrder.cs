
using System.Text.Json.Serialization;

namespace sgp_api.Models;

public partial class PurchaseOrder
{
    public int PurchaseOrderId { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public decimal Amount { get; set; }

    public int? ProviderId { get; set; }

    public int? StatusId { get; set; }

    public string? Notes { get; set; }

    public bool? Active { get; set; }

    public string? OrderNumber { get; set; }

    public bool? Approved { get; set; } = false;

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    [JsonIgnore]
    public virtual Provider? Provider { get; set; }

    public virtual ICollection<PurchaseOrderProduct> PurchaseOrderProducts { get; set; } = new List<PurchaseOrderProduct>();

    public virtual PurchaseStatus? Status { get; set; }
}
