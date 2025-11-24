using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TechnicianDeduction
{
    public int DeductionId { get; set; }

    public int? UserId { get; set; }

    public int? Close_Ticket { get; set; }

    public int? Pending_Ticket { get; set; }

    public string? DeductionDate { get; set; }

    public bool isSend { get; set; }

    public bool? ShowInReport { get; set; }

    public string? Remark { get; set; }

    public bool isBlocked { get; set; }
}
