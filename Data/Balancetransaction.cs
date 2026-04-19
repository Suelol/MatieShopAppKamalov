using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Balancetransaction
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public decimal Amount { get; set; }

    public string? Paymentmethod { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual User User { get; set; } = null!;
}
