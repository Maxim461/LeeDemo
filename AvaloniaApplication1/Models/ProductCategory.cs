using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class ProductCategory
{
    public int Id { get; set; }

    public int Idproduct { get; set; }

    public int Idcategories { get; set; }

    public virtual Product Id1 { get; set; } = null!;

    public virtual Category IdNavigation { get; set; } = null!;
}
