using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MainCities
{
    public long MainCityId { get; set; }

    public string? MainCityName { get; set; }

    public long MainLocationId { get; set; }

    public bool? isHidden { get; set; }

    public bool UnderFLM { get; set; }

    public virtual ICollection<MainAreas> MainAreas { get; set; } = new List<MainAreas>();

    public virtual MainLocations MainLocation { get; set; } = null!;

    public virtual ICollection<ReportTemplate> ReportTemplate { get; set; } = new List<ReportTemplate>();

    public virtual ICollection<SIMs> SIMs { get; set; } = new List<SIMs>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();
}
