using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Servicemaster
{
    public int Id { get; set; }

    public int Serviceid { get; set; }

    public int Masterid { get; set; }

    public bool? Isactive { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
