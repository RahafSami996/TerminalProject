using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class vSLA
{
    public long TicketId { get; set; }

    public int TerminalId { get; set; }

    public int BankId { get; set; }

    public string? BankName { get; set; }

    public int TicketTypeId { get; set; }

    public string? TicketTypeName { get; set; }

    public string? TicketCreateDateTime { get; set; }

    public int? iTicketCreateDate { get; set; }

    public string? RetailerName { get; set; }

    public string? RetailerAddress { get; set; }

    public string? MainCityName { get; set; }

    public string? MainAreaName { get; set; }

    public bool? isMain { get; set; }

    public string? ResponseName { get; set; }

    public string? TicketResponseCreateDateTime { get; set; }

    public int? iTicketResponseCreateDate { get; set; }

    public string? TerminalClass { get; set; }
}
