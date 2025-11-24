using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketsLocation
{
    public int Id { get; set; }

    public long TicketId { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
