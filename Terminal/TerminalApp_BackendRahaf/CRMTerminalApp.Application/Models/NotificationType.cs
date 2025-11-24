using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NotificationType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<Notification> Notification { get; set; } = new List<Notification>();
}
