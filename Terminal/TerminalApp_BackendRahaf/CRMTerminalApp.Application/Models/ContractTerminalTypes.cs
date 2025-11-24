using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ContractTerminalTypes
{
    public int ContractTerminalTypeId { get; set; }

    public int ContractId { get; set; }

    public int TerminalTypeId { get; set; }

    public string? ContractTerminalTypeLeasingValue { get; set; }

    public virtual Contracts Contract { get; set; } = null!;

    public virtual TerminalTypes TerminalType { get; set; } = null!;
}
