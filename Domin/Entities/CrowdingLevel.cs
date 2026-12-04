using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class CrowdingLevel
{
    public int LevelId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<TripCrowdingLog> TripCrowdingLogs { get; set; } = new List<TripCrowdingLog>();
}
