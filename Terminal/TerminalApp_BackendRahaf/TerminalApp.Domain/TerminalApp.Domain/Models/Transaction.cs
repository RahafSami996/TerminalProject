using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Transaction
{
    public long TransactionId { get; set; }

    public long? MarchentId { get; set; }

    public long TerminalId { get; set; }

    public string? CardId { get; set; }

    public string? CardScheme { get; set; }

    public string? StartDateTime { get; set; }

    public string? EndDateTime { get; set; }

    public string? Amount { get; set; }

    public string? StatusCode { get; set; }

    public string? Rnn { get; set; }

    public string? ApprovalCode { get; set; }

    public string? Stan { get; set; }

    public string? XmlReceipet { get; set; }

    public long? IStartDateTime { get; set; }

    public long? IEndDateTime { get; set; }

    public int? Cc { get; set; }

    public long? ReconId { get; set; }

    public string? SStartDateTime { get; set; }

    public string? SEndDateTime { get; set; }

    public int? BankSettlementId { get; set; }

    public string? Email { get; set; }

    public string? Mobile { get; set; }

    public string? TransactionType { get; set; }

    public int TransactionStatus { get; set; }

    public int? RetailerId { get; set; }

    public long? InsertDateTime { get; set; }

    public DateOnly? PartitionDate { get; set; }

    public virtual TransactionsXmlDetail? TransactionsXmlDetail { get; set; }
}
