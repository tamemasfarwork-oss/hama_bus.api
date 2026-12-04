using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Stop
{
    public int StopId { get; set; }

    public string StopName { get; set; } = null!;

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string? Aliases { get; set; }

    public virtual ICollection<Boarding> BoardingDestinationStops { get; set; } = new List<Boarding>();

    public virtual ICollection<Boarding> BoardingStops { get; set; } = new List<Boarding>();

    public virtual ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();

    public virtual ICollection<TripCrowdingLog> TripCrowdingLogs { get; set; } = new List<TripCrowdingLog>();
}
