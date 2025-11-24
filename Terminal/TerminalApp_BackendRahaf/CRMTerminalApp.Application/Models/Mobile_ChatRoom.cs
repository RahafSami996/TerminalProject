using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Mobile_ChatRoom
{
    public long Id { get; set; }

    public string? CurrentUser { get; set; }

    public string? ResiverUser { get; set; }

    public string? sDateTime { get; set; }

    public long? iDateTime { get; set; }
}
