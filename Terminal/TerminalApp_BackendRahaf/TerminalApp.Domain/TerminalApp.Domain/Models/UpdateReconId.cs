using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class UpdateReconId
{
    public long TerminalId { get; set; }

    public string Rrn { get; set; } = null!;

    public long ReconId { get; set; }
}
