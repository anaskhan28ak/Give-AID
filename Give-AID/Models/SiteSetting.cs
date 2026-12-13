using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class SiteSetting
{
    public int SettingId { get; set; }

    public string? OfficeAddress { get; set; }

    public string? Phone { get; set; }

    public string? SupportEmail { get; set; }

    public string? PrimaryDonationUrl { get; set; }

    public string DefaultCurrency { get; set; } = null!;

    public bool ShowQuickDonate { get; set; }

    public string? FacebookUrl { get; set; }

    public string? InstagramUrl { get; set; }

    public string? Xurl { get; set; }

    public string? YoutubeUrl { get; set; }
}
