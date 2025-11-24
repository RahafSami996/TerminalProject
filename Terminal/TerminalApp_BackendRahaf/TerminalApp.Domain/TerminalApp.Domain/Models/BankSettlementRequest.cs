using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankSettlementRequest
{
    public int Id { get; set; }

    public int BankSettlementId { get; set; }

    public int RetailerId { get; set; }

    public int UserId { get; set; }

    public bool ReadyToCompare { get; set; }

    public bool CompareCompleted { get; set; }

    public string? CompareStatus { get; set; }

    public string? RequestDateTime { get; set; }

    public long? IRequestDateTime { get; set; }

    public string? CompletedDateTime { get; set; }

    public long? ICompletedDateTime { get; set; }

    public string? RequestFilePath { get; set; }

    public string? ResultFilePath { get; set; }

    public virtual ICollection<BankSettlementDetail> BankSettlementDetails { get; set; } = new List<BankSettlementDetail>();
}
