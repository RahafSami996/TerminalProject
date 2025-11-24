using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Terminal
{
    public long Id { get; set; }

    public long BankAccountId { get; set; }

    public int RetailerId { get; set; }

    public int LevelId { get; set; }

    public bool IsActive { get; set; }

    public int? NetworkId { get; set; }

    public int? TerminalTypeId { get; set; }

    public long? ILastReconciliationDate { get; set; }

    public string? LastReconciliationDate { get; set; }

    public string? LastTransactionDate { get; set; }

    public long? ILastTransactionDate { get; set; }

    public string? Name { get; set; }

    public string? LastTicketType { get; set; }

    public string? LastTicketCreateDateTime { get; set; }

    public long? ILastTicketCreateDateTime { get; set; }

    public string? LastResponse { get; set; }

    public string? LastResponseDateTime { get; set; }

    public long? ILastResponseDateTime { get; set; }

    public string? LastResponseRemarks { get; set; }

    public virtual BankAccount BankAccount { get; set; } = null!;

    public virtual Level Level { get; set; } = null!;

    public virtual Lookup? Network { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual Lookup? TerminalType { get; set; }
}
