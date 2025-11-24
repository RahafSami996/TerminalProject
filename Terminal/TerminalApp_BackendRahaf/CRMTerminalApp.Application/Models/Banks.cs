using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Banks
{
    public int BankId { get; set; }

    public string? BankName { get; set; }

    public string? BankEmails { get; set; }

    public string? TRSNChar { get; set; }

    public bool MSP { get; set; }

    public bool isHidden { get; set; }

    public virtual ICollection<TerminalInvoiceHistories> TerminalInvoiceHistories { get; set; } = new List<TerminalInvoiceHistories>();

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();
}
