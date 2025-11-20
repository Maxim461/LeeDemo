using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Brand
{
    public string Production { get; set; } = null!;

    public int Id { get; set; }

    public string Namebrands { get; set; } = null!;

    public virtual Product? Product { get; set; }
}
