using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Merchant
{
    public int MerchantId { get; set; }

    public string? MerchantName { get; set; }

    public string? MerchantMobile { get; set; }

    public string? Password { get; set; }

    public string? MerchantEmail { get; set; }

    public int? MerchantCode { get; set; }

    public bool? isActive { get; set; }

    public bool AllowRefund { get; set; }
}
