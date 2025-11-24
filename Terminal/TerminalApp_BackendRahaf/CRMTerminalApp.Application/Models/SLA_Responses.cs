using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SLA_Responses
{
    public int SLA_ResponseId { get; set; }

    public string? SLA_ResponseName { get; set; }

    public virtual ICollection<Responses> Responses { get; set; } = new List<Responses>();
}
