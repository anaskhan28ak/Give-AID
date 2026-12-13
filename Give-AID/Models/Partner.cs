using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Partner
{
    public int PartnerId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Website { get; set; }

    public string? Description { get; set; }

    public string Category { get; set; } = null!;

    public string? LogoPath { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
