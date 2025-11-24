using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryTransferRequest
{
    public int RequestId { get; set; }

    public int CreatedBy { get; set; }

    public int TransferTo { get; set; }

    public string CreatedDate { get; set; } = null!;

    public string? Remark { get; set; }

    public int Status { get; set; }

    public bool IsNotificationSend { get; set; }

    public bool IsTransferredToCustodian { get; set; }

    public virtual ICollection<InventoryTransferDetails> InventoryTransferDetails { get; set; } = new List<InventoryTransferDetails>();
}
