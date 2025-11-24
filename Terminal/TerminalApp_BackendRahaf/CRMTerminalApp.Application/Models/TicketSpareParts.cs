using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketSpareParts
{
    public long TicketSparePartId { get; set; }

    public long TicketId { get; set; }

    public int SparePartId { get; set; }

    public int? TicketSparePartCreatedBy { get; set; }

    public string? TicketSparePartCreateDate { get; set; }

    public string? TicketSparePartApprovedDate { get; set; }

    public string? TicketSparePartApprovedRemarks { get; set; }

    public string? TicketSparePartApprovedBy { get; set; }

    public bool? TicketSparePartIsDeleted { get; set; }

    public int? iTicketSparePartApprovedDate { get; set; }

    public virtual SpareParts SparePart { get; set; } = null!;

    public virtual Ticktes Ticket { get; set; } = null!;
}
