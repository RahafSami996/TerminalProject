using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketsCallBack
{
    public int TicketCallBackId { get; set; }

    public long TicketId { get; set; }

    public string? TicketCallBackClientName { get; set; }

    public string? TicketCallBackClientTelephone { get; set; }

    public string? TicketCallBackRemarks { get; set; }

    public int? TicketCallBackCreatedById { get; set; }

    public string? TicketCallBackCreateDate { get; set; }

    public string? CUSTOMER_SATISFACTION { get; set; }

    public string? NOT_SATISFIED_CUSTOMER_REASON { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
