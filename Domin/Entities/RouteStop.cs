using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class RouteStop
{
    public int RouteStopsId { get; set; }

    public int RouteId { get; set; }

    public int StopId { get; set; }

    public int StopOrder { get; set; }

    public virtual Route Route { get; set; } = null!;

    public virtual Stop Stop { get; set; } = null!;
}
