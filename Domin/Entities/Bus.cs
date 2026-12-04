using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Bus
{
    public int BusId { get; set; }

    public string Model { get; set; } = null!;

    public string PlateNumber { get; set; } = null!;

    public int Capacity { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<BusLocation> BusLocations { get; set; } = new List<BusLocation>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
