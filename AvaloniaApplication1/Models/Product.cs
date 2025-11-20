using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Opisanie { get; set; } = null!;

    public float Cost { get; set; }

    public float Reiting { get; set; }

    public int Idbrand { get; set; }

    public int Iduser { get; set; }

    public virtual User Id1 { get; set; } = null!;

    public virtual Brand IdNavigation { get; set; } = null!;
}
