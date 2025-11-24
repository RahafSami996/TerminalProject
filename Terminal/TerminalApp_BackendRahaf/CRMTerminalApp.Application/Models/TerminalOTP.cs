using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalOTP
{
    public int TerminalId { get; set; }

    public string OTP { get; set; } = null!;
}
