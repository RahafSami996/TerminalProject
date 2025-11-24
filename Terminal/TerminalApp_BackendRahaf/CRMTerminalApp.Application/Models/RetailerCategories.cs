using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class RetailerCategories
{
    public int RetailerCategoryId { get; set; }

    public string? RetailerCategoryName { get; set; }

    public string? RetailerCategoryCluster { get; set; }

    public virtual ICollection<RetailerSubCategories> RetailerSubCategories { get; set; } = new List<RetailerSubCategories>();
}
