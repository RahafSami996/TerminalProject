using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Audit
{
    public int ActionId { get; set; }

    public int ActionCreator { get; set; }

    public string ActionType { get; set; } = null!;

    public string ActionDatetime { get; set; } = null!;

    public int ActionIDate { get; set; }

    public string ActionPage { get; set; } = null!;

    public string? ActionRemarks { get; set; }
}
