using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Permission
{
    public int PermissionId { get; set; }

    public string PermissionName { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
