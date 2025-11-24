using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NewAreas
{
    public int TerminalId { get; set; }

    public long? RetailerId { get; set; }

    public string AreaName { get; set; } = null!;

    public long? MainAreaId { get; set; }
}
