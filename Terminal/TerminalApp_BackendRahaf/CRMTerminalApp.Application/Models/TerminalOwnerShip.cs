using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalOwnerShip
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();
}
