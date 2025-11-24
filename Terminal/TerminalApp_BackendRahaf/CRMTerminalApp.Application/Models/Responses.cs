using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Responses
{
    public int ResponseId { get; set; }

    public string? ResponseName { get; set; }

    public int TicketStatusId { get; set; }

    public int? SLAResponseId { get; set; }

    public string? ResponseClassification { get; set; }

    public bool isHidden { get; set; }

    public string? SLAResponse { get; set; }

    public bool? updateTicketCreateDate { get; set; }

    public bool isShortCloseResponse { get; set; }

    public int? SABBCategoryId { get; set; }

    public bool showInMobileApp { get; set; }

    public bool isRescheduleResponse { get; set; }

    public virtual ICollection<AymakanResponses> AymakanResponses { get; set; } = new List<AymakanResponses>();

    public virtual ICollection<AymakanResponsesOldd> AymakanResponsesOldd { get; set; } = new List<AymakanResponsesOldd>();

    public virtual ICollection<BARQResponses> BARQResponses { get; set; } = new List<BARQResponses>();

    public virtual ICollection<EasierResponses> EasierResponses { get; set; } = new List<EasierResponses>();

    public virtual ICollection<ITS_Respons> ITS_Respons { get; set; } = new List<ITS_Respons>();

    public virtual ICollection<OPALResponses> OPALResponses { get; set; } = new List<OPALResponses>();

    public virtual SLA_Responses? SLAResponseNavigation { get; set; }

    public virtual ICollection<TicketResponses> TicketResponses { get; set; } = new List<TicketResponses>();

    public virtual TicketStatuses TicketStatus { get; set; } = null!;

    public virtual ICollection<TicketTypeResponses> TicketTypeResponses { get; set; } = new List<TicketTypeResponses>();
}
