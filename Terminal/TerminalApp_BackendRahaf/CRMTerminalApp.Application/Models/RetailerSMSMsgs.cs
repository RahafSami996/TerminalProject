using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class RetailerSMSMsgs
{
    public int SMSId { get; set; }

    public string MobileNo { get; set; } = null!;

    public string? SMSBody { get; set; }

    public bool isSent { get; set; }
}
