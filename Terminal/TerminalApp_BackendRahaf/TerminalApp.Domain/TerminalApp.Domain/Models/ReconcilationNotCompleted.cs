using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReconcilationNotCompleted
{
    public long Id { get; set; }

    public string? SXml { get; set; }

    public string? SDateTime { get; set; }
}
