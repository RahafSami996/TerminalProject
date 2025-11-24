using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalRangeHistories
{
    public int TerminalRangeHistoryId { get; set; }

    public int BankId { get; set; }

    public int TerminalTypeId { get; set; }

    public int SPANId { get; set; }

    public int? TerminalRangeHistoryFromTrmId { get; set; }

    public int? TerminalRangeHistoryToTrmId { get; set; }

    public string? TerminalRangeHistoryCreateDate { get; set; }

    public bool? TerminalRangeHistoryIsSheet { get; set; }

    public bool? TerminalRangeHistoryIsDeleted { get; set; }

    public virtual SPANs SPAN { get; set; } = null!;

    public virtual TerminalTypes TerminalType { get; set; } = null!;
}
