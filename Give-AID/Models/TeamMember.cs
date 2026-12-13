using System;
using System.Collections.Generic;

namespace Give_AID.Models;

public partial class TeamMember
{
    public int TeamMemberId { get; set; }

    public string FullName { get; set; } = null!;

    public string RoleTitle { get; set; } = null!;

    public int DisplayOrder { get; set; }
}
