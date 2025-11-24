using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class FSS_SubTicketTypes
{
    public int FSS_SubTicketTypeId { get; set; }

    public string? SubTicketTypeDescription { get; set; }

    public int FSS_TicketTypeId { get; set; }

    public int InterSoftTicketTypeId { get; set; }

    public virtual FSS_TicketTypes FSS_TicketType { get; set; } = null!;

    public virtual TicketTypes InterSoftTicketType { get; set; } = null!;
}
