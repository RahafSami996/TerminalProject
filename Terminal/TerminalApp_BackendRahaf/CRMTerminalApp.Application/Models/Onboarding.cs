using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Onboarding
{
    public int Id { get; set; }

    public int? GroupId { get; set; }

    public int TerminalId { get; set; }

    public int BankId { get; set; }

    public long? Terminal_16_Id { get; set; }

    public string? TRSN { get; set; }

    public int? Network_Id { get; set; }

    public int? TerminalType_Id { get; set; }

    public int? ConnectionType_Id { get; set; }

    public int? SpanType_Id { get; set; }

    public int? SoftwareVersion_Id { get; set; }

    public int? IntegrationType_Id { get; set; }

    public string? TerminalClass { get; set; }

    public string? SubCategory { get; set; }

    public string? BankReferancNumber { get; set; }

    public string? RetailerName { get; set; }

    public string? RetailerBankId { get; set; }

    public string? ContactName { get; set; }

    public string? Mobile { get; set; }

    public string? Telephone { get; set; }

    public string? CRNumber { get; set; }

    public string? InsertDate { get; set; }

    public string? TerminalCoorX { get; set; }

    public string? TerminalCoorY { get; set; }

    public string? ContactBy { get; set; }

    public int? CreatedBy { get; set; }

    public bool IsLock { get; set; }

    public bool IsSMSSent { get; set; }

    public string? SMSSendDate { get; set; }

    public string? CustomerRemark { get; set; }

    public string? CustmerUpdateDataDate { get; set; }

    public bool IsCompleated { get; set; }

    public string? CompleteDate { get; set; }

    public string? installationTime { get; set; }

    public int? InstalledBy { get; set; }

    public string? installationDate { get; set; }

    public bool isOrdered { get; set; }

    public int? MapPolygonId { get; set; }

    public bool IsRegistered { get; set; }

    public string? RetailerBankCoordinator { get; set; }

    public string? Address { get; set; }

    public string? ActualAdress { get; set; }

    public string? TicketBankRequestNo { get; set; }

    public int? TicketTypeId { get; set; }

    public bool isOpendTicket { get; set; }

    public long? TicketId { get; set; }

    public bool isDeleted { get; set; }

    public virtual ConnectionTypes? ConnectionType { get; set; }

    public virtual Users? CreatedByNavigation { get; set; }

    public virtual Users? InstalledByNavigation { get; set; }

    public virtual IntegrationType? IntegrationType { get; set; }

    public virtual NetworkProviders? Network { get; set; }

    public virtual SoftwareVersions? SoftwareVersion { get; set; }

    public virtual SPANs? SpanType { get; set; }

    public virtual TerminalTypes? TerminalType { get; set; }

    public virtual TicketTypes? TicketType { get; set; }
}
