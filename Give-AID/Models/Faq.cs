using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Faq
{
    public int FaqId { get; set; }

    public string Question { get; set; } = null!;

    public string Answer { get; set; } = null!;

    public string Category { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsPublished { get; set; }
}
