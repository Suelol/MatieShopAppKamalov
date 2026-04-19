using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Appointment
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public int Serviceid { get; set; }

    public int Masterid { get; set; }

    public DateTime Appointmentdatetime { get; set; }

    public int Queuenumber { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Master Master { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
