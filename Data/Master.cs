using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Master
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public int Qualificationlevel { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Qualificationrequest> Qualificationrequests { get; set; } = new List<Qualificationrequest>();

    public virtual ICollection<Servicemaster> Servicemasters { get; set; } = new List<Servicemaster>();

    public virtual User User { get; set; } = null!;
}
