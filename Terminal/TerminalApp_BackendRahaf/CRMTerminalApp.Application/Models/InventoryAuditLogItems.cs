using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryAuditLogItems
{
    public int Id { get; set; }

    public int AuditLogId { get; set; }

    public int InventoryId { get; set; }

    public string ItemSerialNumber { get; set; } = null!;

    public virtual InventoryAuditLogs AuditLog { get; set; } = null!;
}
