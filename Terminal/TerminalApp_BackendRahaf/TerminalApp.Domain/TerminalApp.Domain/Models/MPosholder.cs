using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MPosholder
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Mobile { get; set; }

    public long? IStartDateTime { get; set; }

    public long? TerminalId { get; set; }

    public string? CustomerName { get; set; }

    public string? BusinessUnit { get; set; }

    public string? EmployeeCode { get; set; }

    public string? Idnumber { get; set; }

    public int? RetailerId { get; set; }
}
