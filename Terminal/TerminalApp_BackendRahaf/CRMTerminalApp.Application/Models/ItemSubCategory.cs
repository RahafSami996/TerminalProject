using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ItemSubCategory
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string SubCategoryName { get; set; } = null!;

    public bool isHidden { get; set; }

    public virtual ItemCategory Category { get; set; } = null!;

    public virtual ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();
}
