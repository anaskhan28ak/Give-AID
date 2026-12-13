using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Invitation
{
    public int InvitationId { get; set; }

    public int UserId { get; set; }

    public string FriendEmail { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public virtual User User { get; set; } = null!;
}
