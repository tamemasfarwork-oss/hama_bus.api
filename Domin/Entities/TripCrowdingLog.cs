using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class TripCrowdingLog
{
    public int LogId { get; set; }

    public int Crowding { get; set; }

    public string Source { get; set; } = null!;

    public DateTime RecordedAt { get; set; }

    public bool IsSynced { get; set; }

    public DateTime? SyncedAt { get; set; }

    public int TripId { get; set; }

    public int? StopId { get; set; }

    public Guid ClientId { get; set; }

    public virtual CrowdingLevel CrowdingNavigation { get; set; } = null!;

    public virtual Stop? Stop { get; set; }

    public virtual Trip Trip { get; set; } = null!;
}
