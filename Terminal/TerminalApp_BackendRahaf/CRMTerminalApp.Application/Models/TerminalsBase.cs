using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalsBase
{
    public int TerminalId { get; set; }

    public string? TRSN { get; set; }

    public string? OTP { get; set; }
}
