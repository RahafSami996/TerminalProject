using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryRolePermissions
{
    public int RolePermissionId { get; set; }

    public int RoleId { get; set; }

    public int PermissionId { get; set; }

    public virtual InventoryPermissions Permission { get; set; } = null!;

    public virtual InventoryRoles Role { get; set; } = null!;
}
