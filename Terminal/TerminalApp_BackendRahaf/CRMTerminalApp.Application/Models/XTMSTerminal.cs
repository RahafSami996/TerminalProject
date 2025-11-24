using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class XTMSTerminal
{
    public int TerminalId { get; set; }

    public bool TicketCreated { get; set; }

    public int TicketTypeId { get; set; }
}
