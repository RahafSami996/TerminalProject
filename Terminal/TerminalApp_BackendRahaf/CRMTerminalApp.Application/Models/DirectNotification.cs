using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class DirectNotification
{
    public int Id { get; set; }

    public int? FromUserId { get; set; }

    public int? ToUserId { get; set; }

    public string? NotificationDate { get; set; }

    public string? NotificationBody { get; set; }

    public string? InsertBy { get; set; }

    public bool isSend { get; set; }
}
