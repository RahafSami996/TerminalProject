using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ContractCompanies
{
    public int ContractCompanyId { get; set; }

    public int ContractId { get; set; }

    public string? ContractCompanyName { get; set; }

    public string? ContractCompanyValue { get; set; }
}
