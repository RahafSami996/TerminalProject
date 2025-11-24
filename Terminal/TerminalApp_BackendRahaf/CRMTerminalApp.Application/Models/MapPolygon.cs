using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MapPolygon
{
    public int Id { get; set; }

    public string PolygonName { get; set; } = null!;

    public string PolygonData { get; set; } = null!;

    public string? PolygonDescription { get; set; }

    public bool isDeleted { get; set; }

    public long? MainAreaId { get; set; }

    public virtual MainAreas? MainArea { get; set; }
}
