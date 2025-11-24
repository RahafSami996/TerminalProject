using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SpareParts
{
    public int SparePartId { get; set; }

    public string? SparePartCode { get; set; }

    public string? SparePartDesc { get; set; }

    public double? SparePartPrice { get; set; }

    public bool? SparePartIsDeleted { get; set; }

    public virtual ICollection<TicketSpareParts> TicketSpareParts { get; set; } = new List<TicketSpareParts>();
}
