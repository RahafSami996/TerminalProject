using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Terminals
{
    public int TerminalId { get; set; }

    public long? Terminal_16_Id { get; set; }

    public long RetailerId { get; set; }

    public int BankId { get; set; }

    public int NetworkProviderId { get; set; }

    public int ConnectionTypeId { get; set; }

    public int SPANId { get; set; }

    public int SoftwareVersionId { get; set; }

    public int TerminalTypeId { get; set; }

    public long? SIMId { get; set; }

    public int? SimProviderId_deleted { get; set; }

    public string? TerminalSerialNo { get; set; }

    public string? TerminalCreateDate { get; set; }

    public string? TerminalExpDate { get; set; }

    public string? TerminalIPAddress { get; set; }

    public string? TerminalGateway { get; set; }

    public string? TerminalInstallationDate { get; set; }

    public int? iTerminalInstallationDate { get; set; }

    public string? TerminalStatus { get; set; }

    public bool? TerminalIsActive { get; set; }

    public bool? TerminalIsCanceledContract { get; set; }

    public string? TerminalCanceledContractRemarks { get; set; }

    public string? TerminalActivationRemarks { get; set; }

    public bool Transaction_isPurchase { get; set; }

    public bool Transaction_isCashBack { get; set; }

    public bool Transaction_isRefund { get; set; }

    public bool Transaction_isAuthorization { get; set; }

    public bool Transaction_CashAdvance { get; set; }

    public bool Transaction_Atheer { get; set; }

    public bool Transaction_isManualReversal { get; set; }

    public bool? isAutoReconciliated { get; set; }

    public string? IntegrationType { get; set; }

    public string? ReconciliationDate { get; set; }

    public string? ReconciliationTime { get; set; }

    public string? TMSschedule { get; set; }

    public int? iTMSscheduleDate { get; set; }

    public int? iTMSscheduleTime { get; set; }

    public string? ActualTMSUpdateTime { get; set; }

    public int? iActualTMSUpdateDate { get; set; }

    public int? iActualTMSUpdateTime { get; set; }

    public string? TRSN { get; set; }

    public string? Remark { get; set; }

    public bool IsArchive { get; set; }

    public string? OtpCode { get; set; }

    public bool AllowOpenPaperTicket { get; set; }

    public bool isLock { get; set; }

    public int? OwnerShipId { get; set; }

    public bool isTerminalSerialNumberLocked { get; set; }

    public bool isTasahilTerminal { get; set; }

    public int? BankTMSReferenceId { get; set; }

    public virtual Banks Bank { get; set; } = null!;

    public virtual BankTMSReference? BankTMSReference { get; set; }

    public virtual ConnectionTypes ConnectionType { get; set; } = null!;

    public virtual ICollection<NeoleapOTP> NeoleapOTP { get; set; } = new List<NeoleapOTP>();

    public virtual NetworkProviders NetworkProvider { get; set; } = null!;

    public virtual TerminalOwnerShip? OwnerShip { get; set; }

    public virtual ICollection<PaperTicketLog> PaperTicketLog { get; set; } = new List<PaperTicketLog>();

    public virtual ICollection<PulledOutTerminals> PulledOutTerminals { get; set; } = new List<PulledOutTerminals>();

    public virtual Retailers Retailer { get; set; } = null!;

    public virtual SIMs? SIM { get; set; }

    public virtual SPANs SPAN { get; set; } = null!;

    public virtual SoftwareVersions SoftwareVersion { get; set; } = null!;

    public virtual ICollection<TerminalContract> TerminalContract { get; set; } = new List<TerminalContract>();

    public virtual ICollection<TerminalInvoices> TerminalInvoices { get; set; } = new List<TerminalInvoices>();

    public virtual TerminalRetailerInformation? TerminalRetailerInformation { get; set; }

    public virtual TerminalTypes TerminalType { get; set; } = null!;

    public virtual ICollection<TerminalsImages> TerminalsImages { get; set; } = new List<TerminalsImages>();

    public virtual ICollection<TerminalsPaperQuantity> TerminalsPaperQuantity { get; set; } = new List<TerminalsPaperQuantity>();

    public virtual ICollection<Ticktes> Ticktes { get; set; } = new List<Ticktes>();
}
