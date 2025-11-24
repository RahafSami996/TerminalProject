using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ShortLink
{
    public long TransactionId { get; set; }

    public string? ShortLink1 { get; set; }

    public string? ActualLink { get; set; }

    public string? UniquLink { get; set; }

    public int? Smscounter { get; set; }
}
