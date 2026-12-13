using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class AboutPage
{
    public int AboutPageId { get; set; }

    public string Slug { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Subtitle { get; set; }

    public string? Paragraph1 { get; set; }

    public string? Paragraph2 { get; set; }

    public DateTime UpdatedAt { get; set; }
}
