using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SkybandEPOSTicketStatuses
{
    public int EPOS_TicketStatusId { get; set; }

    public string? EPOS_TicketStatusDescription { get; set; }

    public int Intersoft_TicketStatusId { get; set; }
}
