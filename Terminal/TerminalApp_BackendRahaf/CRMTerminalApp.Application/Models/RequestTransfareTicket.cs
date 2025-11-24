using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class RequestTransfareTicket
{
    public long RequestId { get; set; }

    public long TicketId { get; set; }

    public int CreateBy { get; set; }

    public int TransfareTo { get; set; }

    public int isApproved { get; set; }

    public int ResponseId { get; set; }

    public string? Remark { get; set; }

    public string? CreateDate { get; set; }

    public long? AreaId { get; set; }

    public virtual MainAreas? Area { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;

    public virtual Users TransfareToNavigation { get; set; } = null!;
}
