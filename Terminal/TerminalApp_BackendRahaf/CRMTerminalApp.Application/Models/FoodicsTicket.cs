using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class FoodicsTicket
{
    public long TicketId { get; set; }

    public string ReferanceId { get; set; } = null!;

    public long LastTicketResponseId { get; set; }

    public bool isSync { get; set; }
}
