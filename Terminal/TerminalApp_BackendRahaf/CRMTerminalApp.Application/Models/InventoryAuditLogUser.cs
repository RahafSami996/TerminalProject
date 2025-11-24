using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryAuditLogUser
{
    public int Id { get; set; }

    public int ActionId { get; set; }

    public int userId { get; set; }

    public virtual InventoryAuditLogs Action { get; set; } = null!;

    public virtual Users user { get; set; } = null!;
}
