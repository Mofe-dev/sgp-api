using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int? UnitId { get; set; }

    public bool? Active { get; set; } = true;

    public virtual ICollection<PurchaseOrderProduct> PurchaseOrderProducts { get; set; } = new List<PurchaseOrderProduct>();

    public virtual MeasurementUnit? Unit { get; set; }
}
