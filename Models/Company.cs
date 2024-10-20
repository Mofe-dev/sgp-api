using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Company
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }
}
