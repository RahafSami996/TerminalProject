using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class RequestOpenTicket
{
    public int RequestId { get; set; }

    public int TechnicianId { get; set; }

    public int UserReportsToId { get; set; }

    public int TerminalId { get; set; }

    public int TicketTypeId { get; set; }

    public int? RequestStatus { get; set; }

    public string? TicketPriority { get; set; }

    public string? TicketCreateDateTime { get; set; }

    public string? TicketContactName { get; set; }

    public string? TicketContactTelephone { get; set; }

    public string? TicketContactExtraTelephone { get; set; }

    public string? TicketContactBy { get; set; }

    public string? TicketRemark { get; set; }

    public string? TicketBankRequestNo { get; set; }
}
