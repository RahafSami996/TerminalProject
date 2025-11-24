using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SkybandEPOSTicketTypes
{
    public int EPOS_TicketTypeId { get; set; }

    public string? TicketTypeDescription { get; set; }

    public virtual ICollection<SkybandEPOSSubTicketTypes> SkybandEPOSSubTicketTypes { get; set; } = new List<SkybandEPOSSubTicketTypes>();
}
