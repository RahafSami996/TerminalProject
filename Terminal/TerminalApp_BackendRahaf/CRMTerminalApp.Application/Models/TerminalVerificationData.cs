using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalVerificationData
{
    public int TerminalId { get; set; }

    public long TerminalId_16 { get; set; }

    public string? TRSN { get; set; }

    public bool isUpdate { get; set; }
}
