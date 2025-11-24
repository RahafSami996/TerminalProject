using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketSMSSends
{
    public long TicketSMSSendId { get; set; }

    public long TicketId { get; set; }

    public int TechnicianId { get; set; }

    public string? TicketSMSSendBody { get; set; }

    public string? TicketSMSSendTerminalClass { get; set; }

    public string? TicketSMSSendCreateDateTime { get; set; }

    public bool? TicketSMSSendIsSent { get; set; }

    public bool? TicketNotificationIsSent { get; set; }

    public bool? NoAnswerFlag { get; set; }

    public virtual Users Technician { get; set; } = null!;

    public virtual Ticktes Ticket { get; set; } = null!;
}
