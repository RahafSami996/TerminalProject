using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Contracts
{
    public int ContractId { get; set; }

    public string ContractBankName { get; set; } = null!;

    public string? ContractRef { get; set; }

    public string? ContractMcValue { get; set; }

    public string? ContractType { get; set; }

    public string? ContractRangeOperator { get; set; }

    public int? ContractTerminalId { get; set; }

    public int? ContractToTerminalId { get; set; }

    public string? ContractDate { get; set; }

    public int? iContractDate { get; set; }

    public string? ContractUnderWarrantyValue { get; set; }

    public virtual ICollection<ContractTerminalTypes> ContractTerminalTypes { get; set; } = new List<ContractTerminalTypes>();
}
