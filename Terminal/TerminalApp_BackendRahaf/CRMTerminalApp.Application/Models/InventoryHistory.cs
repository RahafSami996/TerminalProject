using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryHistory
{
    public long Id { get; set; }

    public string ItemSN { get; set; } = null!;

    public string? HistoryDateTime { get; set; }

    public string? ItemRelatedToName { get; set; }

    public long? ItemRelatedToId { get; set; }

    public string? Remarks { get; set; }
}
