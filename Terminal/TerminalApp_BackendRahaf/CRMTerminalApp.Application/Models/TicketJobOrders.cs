using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketJobOrders
{
    public long TicketJobOrderId { get; set; }

    public long TicketId { get; set; }

    public int? TicketJobOrderCreatedById { get; set; }

    public string? TicketJobOrderCreatedDate { get; set; }

    public bool? TicketJobOrderIsCompleted { get; set; }

    public bool? IsQualityChecked { get; set; }

    public bool? IsRejected { get; set; }

    public string? JobOrderRejectionNotes { get; set; }

    public int? JobOrderCheckedBy { get; set; }

    public bool IsPickedByJO { get; set; }

    public virtual Users? JobOrderCheckedByNavigation { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
