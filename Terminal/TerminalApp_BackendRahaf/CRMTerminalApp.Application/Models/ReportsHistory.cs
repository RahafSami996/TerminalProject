using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ReportsHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? CreateDate { get; set; }

    public string? ReportLink { get; set; }

    public string? FileName { get; set; }

    public virtual Users User { get; set; } = null!;
}
