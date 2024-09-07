
using System.Text.Json.Serialization;

namespace sgp_api.Models;

public partial class PurchaseOrderProduct
{
    public int? PurchaseOrderId { get; set; }

    public int ProviderProductId { get; set; }

    public int Quantity { get; set; }

    [JsonIgnore]
    public virtual ProviderProduct? ProviderProduct { get; set; } = null!;

    public virtual PurchaseOrder? PurchaseOrder { get; set; } = null!;
}
