using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ItemMasterCategory
{
    public int Id { get; set; }

    public string MasterCategoryName { get; set; } = null!;

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();

    public virtual ICollection<ItemCategory> ItemCategory { get; set; } = new List<ItemCategory>();
}
