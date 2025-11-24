using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class UnProcessedXml
{
    public long Id { get; set; }

    public string SXml { get; set; } = null!;

    public string? SDateTime { get; set; }

    public bool? IsChecked { get; set; }

    public bool? IsArchive { get; set; }
}
