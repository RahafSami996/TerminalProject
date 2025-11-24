using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class PaperTicketLog
{
    public long Id { get; set; }

    public int TerminalId { get; set; }

    public string? ContactName { get; set; }

    public string? ContactNumber { get; set; }

    public string? BankRequestNo { get; set; }

    public string? Address { get; set; }

    public string CreatedDate { get; set; } = null!;

    public int iCreateDate { get; set; }

    public int TicketTypeId { get; set; }

    public bool isTicketOpen { get; set; }

    public bool isCancel { get; set; }

    public virtual Terminals Terminal { get; set; } = null!;

    public virtual TicketTypes TicketType { get; set; } = null!;
}
