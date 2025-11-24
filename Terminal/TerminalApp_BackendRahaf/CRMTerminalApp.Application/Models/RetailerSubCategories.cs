using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class RetailerSubCategories
{
    public int RetailerSubCategoryId { get; set; }

    public int RetailerCategoryId { get; set; }

    public string? RetailerSubCategoryName { get; set; }

    public virtual RetailerCategories RetailerCategory { get; set; } = null!;
}
