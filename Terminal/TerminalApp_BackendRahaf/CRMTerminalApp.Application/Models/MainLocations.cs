using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MainLocations
{
    public long MainLocationId { get; set; }

    public string? MainLocationName { get; set; }

    public bool? isHidden { get; set; }

    public virtual ICollection<MainCities> MainCities { get; set; } = new List<MainCities>();

    public virtual ICollection<ReportTemplate> ReportTemplate { get; set; } = new List<ReportTemplate>();
}
