using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class Query
{
    public int QueryId { get; set; }

    public int? UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string Category { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<QueryReply> QueryReplies { get; set; } = new List<QueryReply>();

    public virtual User? User { get; set; }
}
