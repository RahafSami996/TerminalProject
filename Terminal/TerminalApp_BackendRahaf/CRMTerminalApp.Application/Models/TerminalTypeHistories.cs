using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalTypeHistories
{
    public int TerminalTypeHistoryId { get; set; }

    public int TerminalTypeId { get; set; }

    public int? TerminalTypeHistoryFromTrmId { get; set; }

    public int? TerminalTypeHistoryToTrmId { get; set; }

    public bool? TerminalTypeHistoryIsSheet { get; set; }

    public string? TerminalTypeHistoryCreateDate { get; set; }

    public virtual TerminalTypes TerminalType { get; set; } = null!;
}
