using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class CustodianItem
{
    public int Id { get; set; }

    public string? CustodianName { get; set; }

    public string? CustodianPersonContactName { get; set; }

    public string? CustodianMobile { get; set; }

    public string? CustodianReason { get; set; }
}
