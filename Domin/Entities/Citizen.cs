using System;
using System.Collections.Generic;

namespace Domin.Entities;

public partial class Citizen
{
    public int CitizenId { get; set; }

    public int UserId { get; set; }

    public string NoId { get; set; } = null!;

    public string VerificationStatus { get; set; } = null!;

    public string PassengerType { get; set; } = null!;

    public string? DocumentUrl { get; set; }

    public virtual ICollection<Boarding> Boardings { get; set; } = new List<Boarding>();

    public virtual User User { get; set; } = null!;
}
