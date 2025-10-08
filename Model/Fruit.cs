using System;
using System.Collections.Generic;

namespace 水果練習.Model;

public partial class Fruit
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Price { get; set; }

    public int Quantity { get; set; }

    public virtual ICollection<Cart> Cart { get; set; } = new List<Cart>();
}
