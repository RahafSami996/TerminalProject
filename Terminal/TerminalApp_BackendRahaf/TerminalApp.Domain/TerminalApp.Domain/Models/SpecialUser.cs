using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class SpecialUser
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? UserIdGuid { get; set; }

    public long? IStartDateTime { get; set; }

    public long? IEndDateTime { get; set; }

    public int? RetailerId { get; set; }

    public bool? DashboardCacheDone { get; set; }

    public bool? BranchDashbordCacheDone { get; set; }
}
