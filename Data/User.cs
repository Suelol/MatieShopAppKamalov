using System;
using System.Collections.Generic;

namespace MatieShopApp.Data;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Passwordhash { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public int Roleid { get; set; }

    public decimal Balance { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Balancetransaction> Balancetransactions { get; set; } = new List<Balancetransaction>();

    public virtual Master? Master { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Role Role { get; set; } = null!;
}
