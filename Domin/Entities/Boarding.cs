using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Boarding
{
    public int BoardingId { get; set; }

    public int CitizenId { get; set; }

    public int TripId { get; set; }

    public int StopId { get; set; }

    public DateTime ScanTime { get; set; }

    public string PassengerTypeAtBoarding { get; set; } = null!;

    public int? DestinationStopId { get; set; }

    public Guid ClientId { get; set; }

    public virtual Citizen Citizen { get; set; } = null!;

    public virtual Stop? DestinationStop { get; set; }

    public virtual Stop Stop { get; set; } = null!;

    public virtual Trip Trip { get; set; } = null!;
}
