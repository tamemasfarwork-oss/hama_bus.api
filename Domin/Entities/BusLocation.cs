using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class BusLocation
{
    public int LocationId { get; set; }

    public int TripId { get; set; }

    public int BusId { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public double? Speed { get; set; }

    public DateTime RecordedAt { get; set; }

    public virtual Bus Bus { get; set; } = null!;

    public virtual Trip Trip { get; set; } = null!;
}
