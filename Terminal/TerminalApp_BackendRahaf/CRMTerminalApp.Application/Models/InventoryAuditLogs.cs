using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryAuditLogs
{
    public int Id { get; set; }

    public string? ActionType { get; set; }

    public string? ControllerName { get; set; }

    public string? ActionName { get; set; }

    public int? UserId { get; set; }

    public string? Changes { get; set; }

    public string? FileName { get; set; }

    public string? ItemSerialNumber { get; set; }

    public string? ActionDateTime { get; set; }

    public virtual ICollection<InventoryAuditLogItems> InventoryAuditLogItems { get; set; } = new List<InventoryAuditLogItems>();

    public virtual ICollection<InventoryAuditLogUser> InventoryAuditLogUser { get; set; } = new List<InventoryAuditLogUser>();

    public virtual Users? User { get; set; }
}
