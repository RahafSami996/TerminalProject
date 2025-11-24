using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Notification
{
    public int Id { get; set; }

    public string Text { get; set; } = null!;

    public int Type { get; set; }

    public bool isActive { get; set; }

    public int? UserId { get; set; }

    public int Count { get; set; }

    public int Duration { get; set; }

    public string? LastAppearanceTime { get; set; }

    public string? CreatedTime { get; set; }

    public string? Title { get; set; }

    public bool isInventoryNotification { get; set; }

    public int? RequestId { get; set; }

    public virtual NotificationType TypeNavigation { get; set; } = null!;

    public virtual Users? User { get; set; }
}
