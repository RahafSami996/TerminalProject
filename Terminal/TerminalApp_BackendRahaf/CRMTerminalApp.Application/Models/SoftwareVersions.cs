using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SoftwareVersions
{
    public int SoftwareVersionId { get; set; }

    public string? SoftwareVersionName { get; set; }

    public bool Hidden { get; set; }

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<TerminalTypeSoftwareVersion> TerminalTypeSoftwareVersion { get; set; } = new List<TerminalTypeSoftwareVersion>();

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
