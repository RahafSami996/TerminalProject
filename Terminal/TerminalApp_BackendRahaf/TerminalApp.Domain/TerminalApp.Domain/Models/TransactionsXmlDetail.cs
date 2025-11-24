using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TransactionsXmlDetail
{
    public long TransactionId { get; set; }

    public string? RetailerNameArb { get; set; }

    public string? RetailerNameEng { get; set; }

    public string? AddressArb1 { get; set; }

    public string? AddressEng1 { get; set; }

    public string? DownloadPhone { get; set; }

    public string? BankId { get; set; }

    public string? TerminalId16 { get; set; }

    public string? Mcc { get; set; }

    public string? Version { get; set; }

    public string? TransactionTypeAr { get; set; }

    public string? CardSchemeAr { get; set; }

    public string? CardSchemeEn { get; set; }

    public string? CardExpiryDate { get; set; }

    public string? ResultEn { get; set; }

    public string? ResultAr { get; set; }

    public string? CardholderVerificationEn { get; set; }

    public string? CardholderVerificationAr { get; set; }

    public string? PosEntryMode { get; set; }

    public string? ResponseCode { get; set; }

    public string? Aid { get; set; }

    public string? Tvr { get; set; }

    public string? Tsi { get; set; }

    public string? Cvr { get; set; }

    public string? Aci { get; set; }

    public string? Ac { get; set; }

    public string? Kid { get; set; }

    public string? AdditionalData { get; set; }

    public string? ResponseMessageArabic { get; set; }

    public string? ResponseMessageEnglish { get; set; }

    public string? Par { get; set; }

    public string? Fpan { get; set; }

    public DateOnly? PartitionDate { get; set; }

    public string? VasData { get; set; }

    public virtual Transaction Transaction { get; set; } = null!;
}
