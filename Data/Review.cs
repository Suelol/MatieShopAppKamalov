using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Review
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public int Targetid { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual User User { get; set; } = null!;
}
