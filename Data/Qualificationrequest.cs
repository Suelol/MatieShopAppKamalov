using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Qualificationrequest
{
    public int Id { get; set; }

    public int Masterid { get; set; }

    public int Requestedlevel { get; set; }

    public DateTime? Submittedat { get; set; }

    public virtual Master Master { get; set; } = null!;
}
