using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NetworkProviders
{
    public int NetworkProviderId { get; set; }

    public string? NetworkProviderName { get; set; }

    public bool isHidden { get; set; }

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<SIMProviders> SIMProviders { get; set; } = new List<SIMProviders>();

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
