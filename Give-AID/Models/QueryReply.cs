using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class QueryReply
{
    public int QueryReplyId { get; set; }

    public int QueryId { get; set; }

    public bool IsFromAdmin { get; set; }

    public string Message { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Query Query { get; set; } = null!;
}
