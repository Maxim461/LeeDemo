using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Familia { get; set; } = null!;

    public string Pochta { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateOnly? Data { get; set; }

    public virtual Product? Product { get; set; }
}
