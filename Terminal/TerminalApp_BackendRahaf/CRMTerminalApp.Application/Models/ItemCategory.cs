using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ItemCategory
{
    public int Id { get; set; }

    public int MasterCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public bool isHidden { get; set; }

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();

    public virtual ICollection<ItemSubCategory> ItemSubCategory { get; set; } = new List<ItemSubCategory>();

    public virtual ItemMasterCategory MasterCategory { get; set; } = null!;
}
