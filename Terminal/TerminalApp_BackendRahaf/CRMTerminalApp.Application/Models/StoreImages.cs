using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class StoreImages
{
    public long TicketStoreImageId { get; set; }

    public long TicketId { get; set; }

    public string? ImageType { get; set; }

    public int? CreatedById { get; set; }

    public string? CreatedDate { get; set; }

    public virtual Users? CreatedBy { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;
}
