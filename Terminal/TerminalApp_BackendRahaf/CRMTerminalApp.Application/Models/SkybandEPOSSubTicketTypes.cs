using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SkybandEPOSSubTicketTypes
{
    public int EPOS_SubTicketTypeId { get; set; }

    public string? SubTicketTypeDescription { get; set; }

    public int EPOS_TicketTypeId { get; set; }

    public int InterSoftTicketTypeId { get; set; }

    public virtual SkybandEPOSTicketTypes EPOS_TicketType { get; set; } = null!;

    public virtual TicketTypes InterSoftTicketType { get; set; } = null!;
}
