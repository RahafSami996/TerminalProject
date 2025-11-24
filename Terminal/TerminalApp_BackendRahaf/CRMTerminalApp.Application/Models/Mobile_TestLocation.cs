using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Mobile_TestLocation
{
    public long Id { get; set; }

    public int? UserId { get; set; }

    public string? location { get; set; }
}
