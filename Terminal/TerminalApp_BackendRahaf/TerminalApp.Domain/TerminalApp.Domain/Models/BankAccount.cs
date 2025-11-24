using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankAccount
{
    public long Id { get; set; }

    public long AccountNumber { get; set; }

    public decimal MadaCommission { get; set; }

    public decimal VisaCommission { get; set; }

    public decimal MasterCommission { get; set; }

    public decimal AmericanExpressCommission { get; set; }

    public decimal? Vat { get; set; }

    public int BankId { get; set; }

    public int RetailerId { get; set; }

    public int? LevelId { get; set; }

    public virtual Lookup Bank { get; set; } = null!;

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual ICollection<Terminal> Terminals { get; set; } = new List<Terminal>();
}
