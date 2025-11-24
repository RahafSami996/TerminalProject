using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketResponses
{
    public long TicketResponseId { get; set; }

    public long TicketId { get; set; }

    public int ResponseId { get; set; }

    public int TechnicianId { get; set; }

    public int? TicketResponseCreatedById { get; set; }

    public string? TicketResponseCreateDateTime { get; set; }

    public int? iTicketResponseCreateDate { get; set; }

    public string? TicketResponseScheduleDate { get; set; }

    public string? TicketResponseClientName { get; set; }

    public string? TicketResponsePaperQty { get; set; }

    public string? TicketResponseRemarks { get; set; }

    public bool? TicketResponseIsDeleted { get; set; }

    public int IntegrationTypeId { get; set; }

    public virtual IntegrationType IntegrationType { get; set; } = null!;

    public virtual Responses Response { get; set; } = null!;

    public virtual Ticktes Ticket { get; set; } = null!;

    public virtual ICollection<TicketResponsesLocation> TicketResponsesLocation { get; set; } = new List<TicketResponsesLocation>();
}
