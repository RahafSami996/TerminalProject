using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class LoaderStatus
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string AspUserId { get; set; } = null!;

    public string? Percentage { get; set; }

    public string? Status { get; set; }

    public string? StepName { get; set; }

    public string? Note { get; set; }

    public long? IStartDateTime { get; set; }

    public long? IEndDateTime { get; set; }
}
