using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Audit
{
    public int Id { get; set; }

    public int? RetailerId { get; set; }

    public string? UserName { get; set; }

    public string? PageName { get; set; }

    public string? LogInTime { get; set; }

    public string? LogOutTime { get; set; }

    public string? LoginStatus { get; set; }

    public string? ControllerName { get; set; }

    public string? ActionName { get; set; }

    public string? ActionTime { get; set; }

    public string? Note { get; set; }

    public virtual Retailer? Retailer { get; set; }
}
