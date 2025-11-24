using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class OriginalReconciliationDatum
{
    public string ReconId { get; set; } = null!;

    public string Tid { get; set; } = null!;

    public string ReconDate { get; set; } = null!;

    public string ReconiDate { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Rrn { get; set; } = null!;

    public string Amount { get; set; } = null!;

    public string DateTime { get; set; } = null!;

    public string ResponseCode { get; set; } = null!;

    public string TerminalStatusCode { get; set; } = null!;

    public string ClaimCopy { get; set; } = null!;

    public bool? Flag { get; set; }
}
