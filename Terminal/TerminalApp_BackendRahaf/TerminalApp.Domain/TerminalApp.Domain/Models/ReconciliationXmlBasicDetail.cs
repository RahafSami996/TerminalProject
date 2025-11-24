using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReconciliationXmlBasicDetail
{
    public long Id { get; set; }

    public string? RetailerNameEng { get; set; }

    public string? RetailerNameArb { get; set; }

    public string? AddressEng1 { get; set; }

    public string? AddressArb1 { get; set; }

    public string? DownloadPhone { get; set; }

    public string? BankId { get; set; }

    public string? MerchantId { get; set; }

    public string? TerminalId { get; set; }

    public string? Terminal16Id { get; set; }

    public string? Mcc { get; set; }

    public string? Stan { get; set; }

    public string? Version { get; set; }

    public string? TransactionTypeAr { get; set; }

    public string? TransactionTypeEn { get; set; }

    public string? Status { get; set; }

    public string? StartDateTime { get; set; }

    public string? EndDateTime { get; set; }

    public long ReconcilationId { get; set; }

    public virtual Reconciliation Reconcilation { get; set; } = null!;

    public virtual ICollection<ReconciliationXmlOtherDetail> ReconciliationXmlOtherDetails { get; set; } = new List<ReconciliationXmlOtherDetail>();
}
