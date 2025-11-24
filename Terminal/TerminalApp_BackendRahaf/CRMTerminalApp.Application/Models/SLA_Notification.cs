using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SLA_Notification
{
    public int TicketId { get; set; }

    public int? UserPayroll_Id { get; set; }

    public int? iTicketCreateDate { get; set; }

    public string? TicketCreateDate { get; set; }

    public string? TicketSLAMaxDateTime { get; set; }

    public bool? isWorning { get; set; }

    public bool? isDeduction { get; set; }

    public bool? isSend { get; set; }
}
