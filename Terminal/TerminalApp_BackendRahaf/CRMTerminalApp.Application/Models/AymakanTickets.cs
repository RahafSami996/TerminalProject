using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class AymakanTickets
{
    public int Id { get; set; }

    public int TerminalId { get; set; }

    public long TicketId { get; set; }

    public string? AymakanCity { get; set; }

    public string? Address { get; set; }

    public string? Mobile { get; set; }

    public int? GroupId { get; set; }

    public bool? isLocked { get; set; }

    public bool isSend { get; set; }

    public int isCancel { get; set; }

    public int TicketTypeId { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
