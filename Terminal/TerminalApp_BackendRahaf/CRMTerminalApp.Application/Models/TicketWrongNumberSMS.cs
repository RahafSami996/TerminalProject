using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketWrongNumberSMS
{
    public int Id { get; set; }

    public long TicketId { get; set; }

    public string? sendDateTime { get; set; }

    public long TicketResponseId { get; set; }
}
