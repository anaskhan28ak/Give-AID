using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Campaign
{
    public int CampaignId { get; set; }

    public int NgoId { get; set; }

    public int CauseId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal GoalAmount { get; set; }

    public decimal RaisedAmount { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; }

    public virtual Cause Cause { get; set; } = null!;

    public virtual Ngo Ngo { get; set; } = null!;
}
