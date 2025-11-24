using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankTemplate
{
    public int Id { get; set; }

    public int BankId { get; set; }

    public int RetailerId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Lookup Bank { get; set; } = null!;

    public virtual Retailer Retailer { get; set; } = null!;
}
