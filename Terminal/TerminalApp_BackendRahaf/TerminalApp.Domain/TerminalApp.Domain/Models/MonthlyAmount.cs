using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MonthlyAmount
{
    public int Id { get; set; }

    public string? MonthlyAmount1 { get; set; }

    public int? UserId { get; set; }

    public string? SStartDateTime { get; set; }

    public string? SEndDateTime { get; set; }

    public long? IStartDateTime { get; set; }

    public long? IEndDateTime { get; set; }
}
