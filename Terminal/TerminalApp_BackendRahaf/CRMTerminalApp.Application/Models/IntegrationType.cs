using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class IntegrationType
{
    public int IntegrationTypeId { get; set; }

    public string? IntegrationTypeName { get; set; }

    public bool isHidden { get; set; }

    public virtual ICollection<Onboarding> Onboarding { get; set; } = new List<Onboarding>();

    public virtual ICollection<TicketResponses> TicketResponses { get; set; } = new List<TicketResponses>();
}
