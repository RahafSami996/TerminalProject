using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketStatuses
{
    public int TicketStatusId { get; set; }

    public string? TicketStatusName { get; set; }

    public virtual ICollection<Responses> Responses { get; set; } = new List<Responses>();

    public virtual ICollection<Ticktes> Ticktes { get; set; } = new List<Ticktes>();
}
