using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Route
{
    public int RouteId { get; set; }

    public string RouteCode { get; set; } = null!;

    public string RouteName { get; set; } = null!;

    public string StartPoint { get; set; } = null!;

    public string EndPoint { get; set; } = null!;

    public int EstimatedDuration { get; set; }

    public string Direction { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
