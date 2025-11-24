using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TotalPayment
{
    public int Id { get; set; }

    public string? ApprovedAmount { get; set; }

    public string? DeclinedAmount { get; set; }

    public string? SToDate { get; set; }

    public long? IToDate { get; set; }

    public int? UserId { get; set; }

    public int? RetailerId { get; set; }

    public virtual Retailer? Retailer { get; set; }
}
