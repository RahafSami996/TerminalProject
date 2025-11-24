using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class POSApplication
{
    public int Id { get; set; }

    public int? SoftwareVersionId { get; set; }

    public string? SoftwareVersionName { get; set; }
}
