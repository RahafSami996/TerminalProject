using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NotificationHistory
{
    public int UserId { get; set; }

    public string? NotificationDateTime { get; set; }
}
