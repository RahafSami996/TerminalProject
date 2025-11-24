using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketTypeResponses
{
    public int Id { get; set; }

    public int TicketTypeId { get; set; }

    public int ResponseId { get; set; }

    public virtual Responses Response { get; set; } = null!;

    public virtual TicketTypes TicketType { get; set; } = null!;
}
