using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class trmInvTemp
{
    public int? TerminalId { get; set; }

    public string? PONo { get; set; }

    public string? InvoiceNo { get; set; }
}
