using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ValidateTerminal
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? RetailerId { get; set; }

    public string? RequestDateTime { get; set; }

    public long? IRequestDateTime { get; set; }

    public int? TotalTerminals { get; set; }

    public int? ValidTerminals { get; set; }

    public int? RejectedTerminals { get; set; }

    public bool? IsChecked { get; set; }

    public string? CheckDateTime { get; set; }

    public long? ICheckDateTime { get; set; }

    public int? CheckedBy { get; set; }

    public string? CustomerFileUrl { get; set; }

    public string? HelpDeskFileUrl { get; set; }
}
