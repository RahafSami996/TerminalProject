using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class HostResponseCode
{
    public int Id { get; set; }

    public string? ResponseCode { get; set; }

    public string? ResponseMessageEnglish { get; set; }

    public string? Action { get; set; }
}
