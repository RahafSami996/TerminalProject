using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalSIM_History
{
    public int Id { get; set; }

    public long? TicketId { get; set; }

    public int? TerminalId { get; set; }

    public long? TicketResponseId { get; set; }

    public string? Old_SIM_SN { get; set; }

    public string? New_SIM_SN { get; set; }

    public int? UserId { get; set; }

    public string? CreateDateTime { get; set; }
}
