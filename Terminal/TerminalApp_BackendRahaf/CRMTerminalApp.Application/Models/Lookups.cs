using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Lookups
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? LookupGroupId { get; set; }

    public string? LookupName { get; set; }

    public string? LookupValue { get; set; }
}
