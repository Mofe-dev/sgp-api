using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class PurchaseOrderProduct
{
    public int? PurchaseOrderId { get; set; }

    public int ProviderProductId { get; set; }

    public int Quantity { get; set; }

    public virtual ProviderProduct? ProviderProduct { get; set; } = null!;

    public virtual PurchaseOrder? PurchaseOrder { get; set; } = null!;
}
