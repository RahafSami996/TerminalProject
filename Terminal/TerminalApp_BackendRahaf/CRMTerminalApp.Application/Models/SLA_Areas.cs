using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SLA_Areas
{
    public int SLA_AreaId { get; set; }

    public string? SLA_AreaName { get; set; }

    public virtual ICollection<MainAreas> MainAreas { get; set; } = new List<MainAreas>();
}
