using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class PurchaseStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
