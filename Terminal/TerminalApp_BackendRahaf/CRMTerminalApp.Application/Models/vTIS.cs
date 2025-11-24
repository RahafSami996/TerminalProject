using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class vTIS
{
    public int TerminalId { get; set; }

    public string? RetailerName { get; set; }

    public long TicketId { get; set; }

    public int TicketTypeId { get; set; }

    public string? TicketTypeName { get; set; }

    public string? ResponseName { get; set; }

    public string? TicketResponseCreateDateTime { get; set; }

    public string? TicketCreateDateTime { get; set; }

    public string? TicketStatusName { get; set; }

    public int? iTicketResponseCreateDate { get; set; }

    public int? iTicketCreateDate { get; set; }
}
