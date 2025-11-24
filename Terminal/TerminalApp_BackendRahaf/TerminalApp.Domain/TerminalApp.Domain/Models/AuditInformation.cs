using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class AuditInformation
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? RetailerName { get; set; }

    public string? ActionName { get; set; }

    public string? ActionType { get; set; }

    public string? ActionDateTime { get; set; }

    public string? ActionOn { get; set; }

    public string? Remark { get; set; }
}
