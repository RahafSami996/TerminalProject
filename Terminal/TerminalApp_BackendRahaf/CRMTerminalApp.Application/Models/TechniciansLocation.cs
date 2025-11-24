using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TechniciansLocation
{
    public long Id { get; set; }

    public int? TechnicianId { get; set; }

    public string? CoorX { get; set; }

    public string? CoorY { get; set; }

    public string? DateTime { get; set; }

    public int? iDate { get; set; }

    public int? iTime { get; set; }

    public virtual Users? Technician { get; set; }
}
