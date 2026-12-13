using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class ProgrammeInterest
{
    public int ProgrammeInterestId { get; set; }

    public int ProgrammeId { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Programme Programme { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
