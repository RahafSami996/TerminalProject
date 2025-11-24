using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Notification
{
    public int Id { get; set; }

    public string? MsgEng { get; set; }

    public string? MsgAr { get; set; }

    public string? SDateTime { get; set; }

    public long? IDateTime { get; set; }
}
