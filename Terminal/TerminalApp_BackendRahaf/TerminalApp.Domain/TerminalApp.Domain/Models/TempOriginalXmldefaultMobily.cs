using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TempOriginalXmldefaultMobily
{
    public int Id { get; set; }

    public string? SXml { get; set; }

    public string? SDateTime { get; set; }

    public string? ServiceName { get; set; }

    public bool? IsSent { get; set; }

    public long? TerminalId { get; set; }

    public int? RetailerId { get; set; }

    public bool? ForceRead { get; set; }
}
