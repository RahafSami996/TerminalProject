using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReconciliationXmlOtherDetail
{
    public long Id { get; set; }

    public long BasicDetailsId { get; set; }

    public string? CardSchemeEng { get; set; }

    public string? MadaHostEnglishName { get; set; }

    public string? MadaHostTotaldbeng { get; set; }

    public string? MadaHostTotaldbcount { get; set; }

    public string? MadaHostTotaldbtotalAmount { get; set; }

    public string? MadaHostTotalcreng { get; set; }

    public string? MadaHostTotalcrcount { get; set; }

    public string? MadaHostTotalcrtotalAmount { get; set; }

    public string? MadaHostNaqdeng { get; set; }

    public string? MadaHostNaqdcount { get; set; }

    public string? MadaHostNaqdtotalAmount { get; set; }

    public string? MadaHostCadveng { get; set; }

    public string? MadaHostCadvcount { get; set; }

    public string? MadaHostCadvtotalAmount { get; set; }

    public string? MadaHostAutheng { get; set; }

    public string? MadaHostAuthcount { get; set; }

    public string? MadaHostAuthtotalAmount { get; set; }

    public string? PosterminalEnglishName { get; set; }

    public string? PosterminalArabicName { get; set; }

    public string? PosterminalTotaldbeng { get; set; }

    public string? PosterminalTotaldbcount { get; set; }

    public string? PosterminalTotaldbtotalAmount { get; set; }

    public string? PosterminalTotalcreng { get; set; }

    public string? PosterminalTotalcrcount { get; set; }

    public string? PosterminalTotalcrtotalAmount { get; set; }

    public string? PosterminalNaqdeng { get; set; }

    public string? PosterminalNaqdcount { get; set; }

    public string? PosterminalNaqdtotalAmount { get; set; }

    public string? PosterminalCadveng { get; set; }

    public string? PosterminalCadvcount { get; set; }

    public string? PosterminalCadvtotalAmount { get; set; }

    public string? PosterminalAutheng { get; set; }

    public string? PosterminalAuthcount { get; set; }

    public string? PosterminalAuthtotalAmount { get; set; }

    public string? PosterminaldetailsEnglishName { get; set; }

    public string? PosterminaldetailsPoffeng { get; set; }

    public string? PosterminaldetailsPoffcount { get; set; }

    public string? PosterminaldetailsPofftotalAmount { get; set; }

    public string? PosterminaldetailsPoneng { get; set; }

    public string? PosterminaldetailsPoncount { get; set; }

    public string? PosterminaldetailsPontotalAmount { get; set; }

    public string? PosterminaldetailsPurnaqdeng { get; set; }

    public string? PosterminaldetailsPurnaqdcount { get; set; }

    public string? PosterminaldetailsPurnaqdtotalAmount { get; set; }

    public string? PosterminaldetailsReversaleng { get; set; }

    public string? PosterminaldetailsReversalcount { get; set; }

    public string? PosterminaldetailsReversaltotalAmount { get; set; }

    public string? PosterminaldetailsRefundeng { get; set; }

    public string? PosterminaldetailsRefundcount { get; set; }

    public string? PosterminaldetailsRefundtotalAmount { get; set; }

    public string? PosterminaldetailsCompeng { get; set; }

    public string? PosterminaldetailsCompcount { get; set; }

    public string? PosterminaldetailsComptotalAmount { get; set; }

    public virtual ReconciliationXmlBasicDetail BasicDetails { get; set; } = null!;
}
