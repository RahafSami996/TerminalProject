using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalsUpdateHistory
{
    public long TerminalsUpdateHistoryId { get; set; }

    public int TerminalsUpdateHistoryTerminalId { get; set; }

    public long? TerminalsUpdateHistoryTerminal_16_Id { get; set; }

    public long TerminalsUpdateHistoryRetailerId { get; set; }

    public int TerminalsUpdateHistoryBankId { get; set; }

    public int TerminalsUpdateHistoryNetworkProviderId { get; set; }

    public int TerminalsUpdateHistoryConnectionTypeId { get; set; }

    public int TerminalsUpdateHistorySPANId { get; set; }

    public int TerminalsUpdateHistorySoftwareVersionId { get; set; }

    public int TerminalsUpdateHistoryTerminalTypeId { get; set; }

    public long? TerminalUpdateHistorySIMId { get; set; }

    public string? TerminalsUpdateHistorySerialNo { get; set; }

    public string? TerminalsUpdateHistoryTerminalCreateDate { get; set; }

    public string? TerminalsUpdateHistoryExpDate { get; set; }

    public string? TerminalsUpdateHistoryIPAddress { get; set; }

    public string? TerminalsUpdateHistoryGateway { get; set; }

    public string? TerminalsUpdateHistoryInstallationDate { get; set; }

    public string? TerminalsUpdateHistoryStatus { get; set; }

    public bool? TerminalsUpdateHistoryIsActive { get; set; }

    public bool? TerminalsUpdateHistoryIsCanceledContract { get; set; }

    public string? TerminalsUpdateHistoryCanceledContractRemarks { get; set; }

    public string? TerminalsUpdateHistoryActivationRemarks { get; set; }

    public string? TerminalsUpdateHistoryCreateDateTime { get; set; }

    public int? TerminalsUpdateHistoryCreatedBy { get; set; }

    public bool? TerminalsUpdateHistoryIsApproved { get; set; }

    public int? TerminalUpdateHistoryiCreateDateTime { get; set; }

    public bool TerminalUpdateHistoryTransaction_isPurchase { get; set; }

    public bool TerminalUpdateHistoryTransaction_isCashBack { get; set; }

    public bool TerminalUpdateHistoryTransaction_isRefund { get; set; }

    public bool TerminalUpdateHistoryTransaction_isAuthorization { get; set; }

    public bool TerminalUpdateHistoryTransaction_CashAdvance { get; set; }

    public bool TerminalUpdateHistoryTransaction_Atheer { get; set; }

    public bool TerminalUpdateHistoryTransaction_isManualReversal { get; set; }

    public bool? TerminalUpdateHistoryisAutoReconciliated { get; set; }

    public string? TerminalUpdateHistoryIntegrationType { get; set; }

    public string? TerminalUpdateHistoryReconciliationDate { get; set; }

    public string? TerminalUpdateHistoryReconciliationTime { get; set; }

    public string? TerminalUpdateHistoryTRSM { get; set; }

    public virtual Banks TerminalsUpdateHistoryBank { get; set; } = null!;

    public virtual ConnectionTypes TerminalsUpdateHistoryConnectionType { get; set; } = null!;

    public virtual Users? TerminalsUpdateHistoryCreatedByNavigation { get; set; }

    public virtual NetworkProviders TerminalsUpdateHistoryNetworkProvider { get; set; } = null!;

    public virtual Retailers TerminalsUpdateHistoryRetailer { get; set; } = null!;

    public virtual SPANs TerminalsUpdateHistorySPAN { get; set; } = null!;

    public virtual SoftwareVersions TerminalsUpdateHistorySoftwareVersion { get; set; } = null!;

    public virtual TerminalTypes TerminalsUpdateHistoryTerminalType { get; set; } = null!;
}
