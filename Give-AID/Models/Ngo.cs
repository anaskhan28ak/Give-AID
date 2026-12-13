using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Ngo
{
    public int NgoId { get; set; }

    public string Name { get; set; } = null!;

    public string RegistrationBody { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public string? OperatingCities { get; set; }

    public string? ContactEmail { get; set; }

    public string? Website { get; set; }

    public string? Description { get; set; }

    public string? LogoPath { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();

    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Programme> Programmes { get; set; } = new List<Programme>();

    public virtual ICollection<Cause> Causes { get; set; } = new List<Cause>();
}
