using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Programme
{
    public int ProgrammeId { get; set; }

    public int NgoId { get; set; }

    public string Title { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateOnly StartDate { get; set; }

    public string Status { get; set; } = null!;

    public string? ImagePath { get; set; }

    public virtual Ngo Ngo { get; set; } = null!;

    public virtual ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();
}
