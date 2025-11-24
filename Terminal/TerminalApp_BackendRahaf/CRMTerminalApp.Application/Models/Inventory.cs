using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Inventory
{
    public int Id { get; set; }

    public string ItemSN { get; set; } = null!;

    public string? ItemTypeName { get; set; }

    public int? ItemTypeId { get; set; }

    public string? ItemOwner { get; set; }

    public string? ItemRelatedToName { get; set; }

    public long? ItemRelatedToId { get; set; }

    public string? ItemTransferDateTime { get; set; }

    public long? iItemTransferDateTime { get; set; }

    public string? RAKNumber { get; set; }

    public string? ItemStatus { get; set; }

    public int? ItemMasterCategoryId { get; set; }

    public int? ItemCategoryId { get; set; }

    public int? ItemSubCategoryId { get; set; }

    public virtual ICollection<InventoryTransferDetails> InventoryTransferDetails { get; set; } = new List<InventoryTransferDetails>();

    public virtual ItemCategory? ItemCategory { get; set; }

    public virtual ItemMasterCategory? ItemMasterCategory { get; set; }

    public virtual ItemSubCategory? ItemSubCategory { get; set; }
}
