using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class WasslTickets
{
    public int Id { get; set; }

    public int? TerminalId { get; set; }

    public long TicketId { get; set; }

    public string? WasslAreaName { get; set; }

    public string? FullAddress { get; set; }

    public string? Mobile { get; set; }

    public bool? isSend { get; set; }

    public int isCanceled { get; set; }

    public bool? isLocked { get; set; }

    public int? GroupId { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
