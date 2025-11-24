using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class PulledOutTerminals
{
    public int PulledOutId { get; set; }

    public int? TerminalId { get; set; }

    public long? Terminal_16 { get; set; }

    public long? TicketId { get; set; }

    public string? TerminalSerialNo { get; set; }

    public string? SIM_SN { get; set; }

    public string? PulledOutDate { get; set; }

    public virtual Terminals? Terminal { get; set; }

    public virtual Ticktes? Ticket { get; set; }
}
