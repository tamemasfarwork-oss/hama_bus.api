using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Driver
{
    public int DriverId { get; set; }

    public int UserId { get; set; }

    public string DriverType { get; set; } = null!;

    public string LicenseNumber { get; set; } = null!;

    public DateOnly LicenseExpiry { get; set; }

    public string BadgeNumber { get; set; } = null!;

    public string ShiftStatus { get; set; } = null!;

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();

    public virtual User User { get; set; } = null!;
}
