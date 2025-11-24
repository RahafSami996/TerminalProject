using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class AndroidUserSessions
{
    public long SessionId { get; set; }

    public int UserId { get; set; }

    public string DateTime { get; set; } = null!;

    public bool Active { get; set; }

    public string? LastActivityDateTime { get; set; }
}
