using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalInvoices
{
    public int TerminalInvoiceId { get; set; }

    public int? TerminalInvoiceHistoryId { get; set; }

    public int? TerminalId { get; set; }

    public string? TerminalInvoiceNo { get; set; }

    public string? TerminalInvoiceDate { get; set; }

    public string? TerminalInvoicePONo { get; set; }

    public virtual Terminals? Terminal { get; set; }
}
