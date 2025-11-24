using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class VerifyCode
{
    public int Id { get; set; }

    public int RetailerId { get; set; }

    public int UserId { get; set; }

    public string Code { get; set; } = null!;

    public string ValidityDate { get; set; } = null!;

    public long IValidityDate { get; set; }

    public string ExpiryDate { get; set; } = null!;

    public long IExpiryDate { get; set; }

    public bool IsUsed { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
