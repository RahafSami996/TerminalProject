using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class FSS_TicketTypes
{
    public int FSS_TicketTypeId { get; set; }

    public string? TicketTypeDescription { get; set; }

    public virtual ICollection<FSS_SubTicketTypes> FSS_SubTicketTypes { get; set; } = new List<FSS_SubTicketTypes>();
}
