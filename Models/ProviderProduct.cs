using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class ProviderProduct
{
    public int? ProviderId { get; set; }

    public int? ProductId { get; set; }

    public decimal? Price { get; set; }

    public int? UnitId { get; set; }

    public int ProviderProductId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Provider? Provider { get; set; }

    public virtual ICollection<PurchaseOrderProduct> PurchaseOrderProducts { get; set; } = new List<PurchaseOrderProduct>();

    public virtual MeasurementUnit? Unit { get; set; }
}
