using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankSettlementDetail
{
    public int Id { get; set; }

    public int BankSettlementId { get; set; }

    public int TerminalId { get; set; }

    public string Amount { get; set; } = null!;

    public string Rnn { get; set; } = null!;

    public string? ApprovalCode { get; set; }

    public int? TransactionMonth { get; set; }

    public int? TransactionYear { get; set; }

    public bool IsAvailable { get; set; }

    public bool CompareCompleted { get; set; }

    public virtual BankSettlementRequest BankSettlement { get; set; } = null!;
}
