using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class FSS_TicketStatuses
{
    public int FSS_TicketStatusId { get; set; }

    public string? FSS_TicketStatusDescription { get; set; }

    public int Intersoft_TicketStatusId { get; set; }
}
