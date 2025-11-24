using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryPermissions
{
    public int PermissionId { get; set; }

    public string PermissionName { get; set; } = null!;

    public string? Description { get; set; }

    public bool isActive { get; set; }

    public virtual ICollection<InventoryRolePermissions> InventoryRolePermissions { get; set; } = new List<InventoryRolePermissions>();
}
