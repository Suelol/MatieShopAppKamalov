using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Collection
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Servicecollection> Servicecollections { get; set; } = new List<Servicecollection>();
}
