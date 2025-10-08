using System;
using System.Collections.Generic;

namespace 水果練習.Model;

public partial class Cart
{
    public Guid CartId { get; set; }

    public string FruitId { get; set; } = null!;

    public int Quantity { get; set; }

    public virtual Fruit Fruit { get; set; } = null!;
}
