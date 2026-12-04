using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Trip
{
    public int TripId { get; set; }

    public DateOnly TripDate { get; set; }

    public string Shift { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int DriverId { get; set; }

    public int BusId { get; set; }

    public int RouteId { get; set; }

    public string? Direction { get; set; }

    public virtual ICollection<Boarding> Boardings { get; set; } = new List<Boarding>();

    public virtual Bus Bus { get; set; } = null!;

    public virtual ICollection<BusLocation> BusLocations { get; set; } = new List<BusLocation>();

    public virtual Driver Driver { get; set; } = null!;

    public virtual Route Route { get; set; } = null!;

    public virtual ICollection<TripCrowdingLog> TripCrowdingLogs { get; set; } = new List<TripCrowdingLog>();
}
