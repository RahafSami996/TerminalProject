using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class FLMTickets
{
    public long Id { get; set; }

    public long TicketId { get; set; }

    public string? CreateDate { get; set; }

    public string? CreateTime { get; set; }

    public int? iCreateDate { get; set; }

    public bool IsTaken { get; set; }

    public bool NeedAction { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
