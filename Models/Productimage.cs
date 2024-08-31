using System;
using System.Collections.Generic;

namespace sgp_api.Models;

public partial class Productimage
{
    public int Productimageid { get; set; }

    public int Productid { get; set; }

    public string Imageurl { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
