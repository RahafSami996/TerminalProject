using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class BankTMSReference
{
    public int Id { get; set; }

    public string ReferenceName { get; set; } = null!;

    public bool isDeleted { get; set; }

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();
}
