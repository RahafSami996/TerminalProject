using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReportRequestTerminal
{
    public int Id { get; set; }

    public int RportRequestId { get; set; }

    public virtual ReportRequest RportRequest { get; set; } = null!;
}
