using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class onBoardingAttempt
{
    public int Id { get; set; }

    public int? GroupId { get; set; }

    public string? AttemptTime { get; set; }

    public string? ContactBy { get; set; }

    public int CreatedBy { get; set; }

    public string? Remark { get; set; }

    public virtual Users CreatedByNavigation { get; set; } = null!;
}
