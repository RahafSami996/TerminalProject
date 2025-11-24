using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalInvoiceHistories
{
    public int TerminalInvoiceHistoryId { get; set; }

    public int BankId { get; set; }

    public int? TerminalInvoiceHistoryFromTrmId { get; set; }

    public int? TerminalInvoiceHistoryToTrmId { get; set; }

    public string? TerminalInvoiceHistoryNo { get; set; }

    public string? TerminalInvoiceHistoryDate { get; set; }

    public string? TerminalInvoiceHistoryCreatedDate { get; set; }

    public string? TerminalInvoiceHistoryPONo { get; set; }

    public string? TerminalInvoiceHistoryTerminalType { get; set; }

    public bool? TerminalInvoiceHistoryIsDeleted { get; set; }

    public virtual Banks Bank { get; set; } = null!;
}
