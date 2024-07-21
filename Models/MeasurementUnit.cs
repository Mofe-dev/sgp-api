using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class MeasurementUnit
{
    public int UnitId { get; set; }

    public string UnitName { get; set; } = null!;

    public string UnitSymbol { get; set; } = null!;

    public string? Description { get; set; }

    public bool? Active { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
