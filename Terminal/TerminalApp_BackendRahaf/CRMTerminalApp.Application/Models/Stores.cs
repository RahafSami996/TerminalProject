using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Stores
{
    public int StoreId { get; set; }

    public string? StoreName { get; set; }

    public int? StoreKeeperId { get; set; }

    public virtual Users? StoreKeeper { get; set; }
}
