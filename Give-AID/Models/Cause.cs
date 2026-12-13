using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Cause
{
    public int CauseId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsZakatEligible { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();

    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    public virtual ICollection<Ngo> Ngos { get; set; } = new List<Ngo>();
}
