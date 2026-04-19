using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Durationminutes { get; set; }

    public DateTime? Lastmodified { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Servicecollection> Servicecollections { get; set; } = new List<Servicecollection>();

    public virtual ICollection<Servicemaster> Servicemasters { get; set; } = new List<Servicemaster>();
}
