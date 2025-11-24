using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class UserInventoryPermissions
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public bool AllowImportInventory { get; set; }

    public bool AllowHistoryInvnetory { get; set; }

    public virtual Users User { get; set; } = null!;
}
