using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class EventRegistration
{
    public int EventRegistrationId { get; set; }

    public int EventId { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
