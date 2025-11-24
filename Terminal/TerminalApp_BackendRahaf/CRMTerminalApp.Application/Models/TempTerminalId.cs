using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TempTerminalId
{
    public int Id { get; set; }

    public long? TerminalId { get; set; }

    public string? TerminalSN { get; set; }

    public string? SimSN { get; set; }
}
