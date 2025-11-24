using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MissedReconciliationTransaction
{
    public string Type { get; set; } = null!;

    public string Rrn { get; set; } = null!;

    public string Amount { get; set; } = null!;

    public string DateTime { get; set; } = null!;

    public string? ResponseCode { get; set; }

    public string? TerminalStatusCode { get; set; }

    public string? ClaimCopy { get; set; }

    public string? Pem { get; set; }

    public string? Em { get; set; }

    public string? Tvr { get; set; }

    public string? Tsi { get; set; }

    public string? Cvr { get; set; }

    public string? Aci { get; set; }

    public string? Crypt { get; set; }

    public string? Aid { get; set; }

    public string? PerStartDateTime { get; set; }

    public string? PerEndDateTime { get; set; }

    public string? Pan { get; set; }

    public string? Applbl { get; set; }

    public string? Expdate { get; set; }

    public string? Apvcd { get; set; }

    public string? Scid { get; set; }

    public string? Sales { get; set; }

    public string? Cash { get; set; }

    public string? RetailerNameEng { get; set; }

    public string? RetailerNameArb { get; set; }

    public string? AddressEng1 { get; set; }

    public string? AddressEng2 { get; set; }

    public string? AddressArb1 { get; set; }

    public string? AddressArb2 { get; set; }

    public string? DownloadPhone { get; set; }

    public string? BankId { get; set; }

    public string? MerchantId { get; set; }

    public string TerminalId { get; set; } = null!;

    public string? Mcc { get; set; }

    public string? Stan { get; set; }

    public string? Version { get; set; }

    public string? Kid { get; set; }

    public string? Par { get; set; }

    public string? Fpan { get; set; }

    public bool? IsRead { get; set; }

    public long? ReconId { get; set; }

    public string? AddData { get; set; }

    public string? InsertDateTime { get; set; }
}
