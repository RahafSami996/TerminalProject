using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class IntegrationTransaction
{
    public int TransactionId { get; set; }

    public string? Tid { get; set; }

    public string? Sn { get; set; }

    public string? OrderId { get; set; }

    public string? Rrn { get; set; }

    public string? StatusCode { get; set; }

    public string? ActionCode { get; set; }

    public string? AuthCode { get; set; }

    public string? Amount { get; set; }

    public string? TransactionDateTime { get; set; }

    public string? Stan { get; set; }

    public string? CardSchemeId { get; set; }

    public string? CardNum { get; set; }

    public string? CardExp { get; set; }

    public string? CardScheme { get; set; }

    public string? CardType { get; set; }

    public string? Aid { get; set; }

    public string? Bankid { get; set; }

    public string? MerchantId { get; set; }
}
