using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketResponsesLocation
{
    public long LocationId { get; set; }

    public long? TicketResponseId { get; set; }

    public long? TicketId { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public int? UserId { get; set; }

    public string? CreateDateTime { get; set; }

    public virtual Ticktes? Ticket { get; set; }

    public virtual TicketResponses? TicketResponse { get; set; }
}
