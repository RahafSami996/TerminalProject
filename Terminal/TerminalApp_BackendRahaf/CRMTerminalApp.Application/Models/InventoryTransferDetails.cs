using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryTransferDetails
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int InventoryId { get; set; }

    public string ItemSN { get; set; } = null!;

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual InventoryTransferRequest Request { get; set; } = null!;
}
