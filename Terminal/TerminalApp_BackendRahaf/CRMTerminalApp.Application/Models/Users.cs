using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Users
{
    public int UserId { get; set; }

    public int UserGroupId { get; set; }

    public string? UserName { get; set; }

    public string? UserPassword { get; set; }

    public int? UserReportsToId { get; set; }

    public string? UserEmail { get; set; }

    public string? UserMobile { get; set; }

    public bool? UserIsActive { get; set; }

    public int? TechnicianTotalDailyTickets { get; set; }

    public int? UserPayroll_Id { get; set; }

    public string? UserExpiryDate { get; set; }

    public int? iUserExpiryDate { get; set; }

    public bool TRSMAuthorized { get; set; }

    public bool AllowAndroidAppOnDiffDevice { get; set; }

    public bool TechLocationPageAuth { get; set; }

    public bool? DownloadPOSApp { get; set; }

    public bool? TransferTickets { get; set; }

    public string? DeviceName { get; set; }

    public bool isPasswordChangeRequired { get; set; }

    public bool? POS_Techician { get; set; }

    public bool? AllowSendOtp { get; set; }

    public bool AllowCheckRegistration { get; set; }

    public bool AllowCheckRegistrationBulk { get; set; }

    public bool AllowEditTicketLastResponse { get; set; }

    public bool AllowCancellWASALTicket { get; set; }

    public bool AllowCancelAymakanTicket { get; set; }

    public bool AllowUpdateTerminalSerialNo { get; set; }

    public bool AllowOpenTicket { get; set; }

    public bool AllowCancelEasierTicket { get; set; }

    public bool AllowUpdateSystemData { get; set; }

    public bool AllowReqAddUser { get; set; }

    public bool AllowReadQRApp { get; set; }

    public bool AllowCancelITSTicket { get; set; }

    public bool AllowReOpenTicket { get; set; }

    public bool AllowOpenAymakanPaper { get; set; }

    public bool AllowCancelBARQTicket { get; set; }

    public bool AllowCancelOPALTicket { get; set; }

    public bool AllowQRIntegration { get; set; }

    public bool AllowQRAdminMenu { get; set; }

    public bool AllowTerminalConfiguration { get; set; }

    public bool AllowGenerateTerminalTicketReport { get; set; }

    public bool IsFLMUser { get; set; }

    public bool AllowOnBoardingPage { get; set; }

    public bool AllowAreasMapPage { get; set; }

    public bool AllowOperationDashboardPage { get; set; }

    public bool AllowSupportByPhoneRes { get; set; }

    public bool AllowInventoryPage { get; set; }

    public bool AllowNeoleapOTPPage { get; set; }

    public bool isTasahilUser { get; set; }

    public virtual ICollection<InventoryAuditLogUser> InventoryAuditLogUser { get; set; } = new List<InventoryAuditLogUser>();

    public virtual ICollection<InventoryAuditLogs> InventoryAuditLogs { get; set; } = new List<InventoryAuditLogs>();

    public virtual ICollection<InventoryUserRole> InventoryUserRole { get; set; } = new List<InventoryUserRole>();

    public virtual ICollection<LoginOTP> LoginOTP { get; set; } = new List<LoginOTP>();

    public virtual ICollection<MobilePrivilege> MobilePrivilege { get; set; } = new List<MobilePrivilege>();

    public virtual ICollection<NeoleapOTP> NeoleapOTP { get; set; } = new List<NeoleapOTP>();

    public virtual ICollection<Notification> Notification { get; set; } = new List<Notification>();

    public virtual ICollection<Onboarding> OnboardingCreatedByNavigation { get; set; } = new List<Onboarding>();

    public virtual ICollection<Onboarding> OnboardingInstalledByNavigation { get; set; } = new List<Onboarding>();

    public virtual ICollection<OtpData> OtpData { get; set; } = new List<OtpData>();

    public virtual ICollection<ReportTemplate> ReportTemplate { get; set; } = new List<ReportTemplate>();

    public virtual ICollection<ReportsHistory> ReportsHistory { get; set; } = new List<ReportsHistory>();

    public virtual ICollection<RequestTransfareTicket> RequestTransfareTicket { get; set; } = new List<RequestTransfareTicket>();

    public virtual ICollection<Simulator> Simulator { get; set; } = new List<Simulator>();

    public virtual ICollection<StoreImages> StoreImages { get; set; } = new List<StoreImages>();

    public virtual ICollection<Stores> Stores { get; set; } = new List<Stores>();

    public virtual ICollection<TechnicianAreas> TechnicianAreas { get; set; } = new List<TechnicianAreas>();

    public virtual ICollection<TechnicianTicketType> TechnicianTicketType { get; set; } = new List<TechnicianTicketType>();

    public virtual ICollection<TechniciansLocation> TechniciansLocation { get; set; } = new List<TechniciansLocation>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();

    public virtual ICollection<TicketJobOrders> TicketJobOrders { get; set; } = new List<TicketJobOrders>();

    public virtual ICollection<TicketSMSSends> TicketSMSSends { get; set; } = new List<TicketSMSSends>();

    public virtual UserGroups UserGroup { get; set; } = null!;

    public virtual ICollection<UserInventoryPermissions> UserInventoryPermissions { get; set; } = new List<UserInventoryPermissions>();

    public virtual ICollection<onBoardingAttempt> onBoardingAttempt { get; set; } = new List<onBoardingAttempt>();

    public virtual ICollection<Permissions> Permission { get; set; } = new List<Permissions>();
}
