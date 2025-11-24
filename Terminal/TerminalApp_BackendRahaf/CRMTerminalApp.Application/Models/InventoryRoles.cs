using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class InventoryRoles
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public string? Description { get; set; }

    public bool isActive { get; set; }

    public bool isAdmin { get; set; }

    public virtual ICollection<InventoryRolePermissions> InventoryRolePermissions { get; set; } = new List<InventoryRolePermissions>();

    public virtual ICollection<InventoryUserRole> InventoryUserRole { get; set; } = new List<InventoryUserRole>();
}
