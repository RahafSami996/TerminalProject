using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalTypes
{
    public int TerminalTypeId { get; set; }

    public string? TerminalTypeName { get; set; }

    public bool? Hidden { get; set; }

    public virtual ICollection<ContractTerminalTypes> ContractTerminalTypes { get; set; } = new List<ContractTerminalTypes>();

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<TerminalRangeHistories> TerminalRangeHistories { get; set; } = new List<TerminalRangeHistories>();

    public virtual ICollection<TerminalTypeHistories> TerminalTypeHistories { get; set; } = new List<TerminalTypeHistories>();

    public virtual ICollection<TerminalTypeSoftwareVersion> TerminalTypeSoftwareVersion { get; set; } = new List<TerminalTypeSoftwareVersion>();

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
