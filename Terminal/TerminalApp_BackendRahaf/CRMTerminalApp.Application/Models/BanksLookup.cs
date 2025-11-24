using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class BanksLookup
{
    public int Id { get; set; }

    public string? BankName { get; set; }

    public string? BankNameEn { get; set; }

    public string? BankNameAr { get; set; }
}
