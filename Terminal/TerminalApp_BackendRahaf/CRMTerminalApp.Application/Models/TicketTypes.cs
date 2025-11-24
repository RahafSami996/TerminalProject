using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketTypes
{
    public int TicketTypeId { get; set; }

    public string? TicketTypeName { get; set; }

    public bool? ShowInSLA { get; set; }

    public bool UnderFLM { get; set; }

    public string? MainTicketTypeName { get; set; }

    public bool isDeleted { get; set; }

    public virtual ICollection<FSS_SubTicketTypes> FSS_SubTicketTypes { get; set; } = new List<FSS_SubTicketTypes>();

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<PaperTicketLog> PaperTicketLog { get; set; } = new List<PaperTicketLog>();

    public virtual ICollection<ReportTemplate> ReportTemplate { get; set; } = new List<ReportTemplate>();

    public virtual ICollection<SkybandEPOSSubTicketTypes> SkybandEPOSSubTicketTypes { get; set; } = new List<SkybandEPOSSubTicketTypes>();

    public virtual ICollection<TechnicianTicketType> TechnicianTicketType { get; set; } = new List<TechnicianTicketType>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();

    public virtual ICollection<TicketTypeResponses> TicketTypeResponses { get; set; } = new List<TicketTypeResponses>();

    public virtual ICollection<Ticktes> Ticktes { get; set; } = new List<Ticktes>();
}
