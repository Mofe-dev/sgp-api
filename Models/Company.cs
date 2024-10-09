using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Company
{
    public required string Name { get; set; }

    public required string Address { get; set; }

    public required string Email { get; set; }

    public required string Phone { get; set; }
}
