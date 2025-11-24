using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TechnicianTicketType
{
    public int Id { get; set; }

    public int TechnicianId { get; set; }

    public int TicketTypeId { get; set; }

    public long AreaId { get; set; }

    public virtual MainAreas Area { get; set; } = null!;

    public virtual Users Technician { get; set; } = null!;

    public virtual TicketTypes TicketType { get; set; } = null!;
}
