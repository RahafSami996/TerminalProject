using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SIMProviders
{
    public int SIMProviderId { get; set; }

    public string? SIMProviderName { get; set; }

    public int? NetworkProviderId { get; set; }

    public virtual NetworkProviders? NetworkProvider { get; set; }

    public virtual ICollection<SIMs> SIMs { get; set; } = new List<SIMs>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
