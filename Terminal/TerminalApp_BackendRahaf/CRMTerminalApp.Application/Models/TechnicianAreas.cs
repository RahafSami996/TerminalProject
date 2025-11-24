using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TechnicianAreas
{
    public int TechnicianId { get; set; }

    public long AreaId { get; set; }

    public virtual Users Technician { get; set; } = null!;
}
