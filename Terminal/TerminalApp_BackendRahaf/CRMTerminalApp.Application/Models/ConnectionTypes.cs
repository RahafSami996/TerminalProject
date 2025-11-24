using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ConnectionTypes
{
    public int ConnectionTypeId { get; set; }

    public string? ConnectionTypeName { get; set; }

    public bool? isHiddin { get; set; }

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
