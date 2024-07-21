using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public bool? Active { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
