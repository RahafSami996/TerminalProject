using System;
using System.Collections.Generic;
using CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CRMTerminalApp.Infrastructure.CRMTerminalApp.Infrastructure;

public partial class CRMTerminalDbContext : DbContext
{
    public CRMTerminalDbContext(DbContextOptions<CRMTerminalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AndroidErrorLogs> AndroidErrorLogs { get; set; }

    public virtual DbSet<AndroidUserSessions> AndroidUserSessions { get; set; }

    public virtual DbSet<Audit> Audit { get; set; }

    public virtual DbSet<AymakanCities> AymakanCities { get; set; }

    public virtual DbSet<AymakanResponses> AymakanResponses { get; set; }

    public virtual DbSet<AymakanResponsesOldd> AymakanResponsesOldd { get; set; }

    public virtual DbSet<AymakanTickets> AymakanTickets { get; set; }

    public virtual DbSet<BARQCities> BARQCities { get; set; }

    public virtual DbSet<BARQResponses> BARQResponses { get; set; }

    public virtual DbSet<BARQTickets> BARQTickets { get; set; }

    public virtual DbSet<BankTMSReference> BankTMSReference { get; set; }

    public virtual DbSet<Banks> Banks { get; set; }

    public virtual DbSet<BanksLookup> BanksLookup { get; set; }

    public virtual DbSet<Chat> Chat { get; set; }

    public virtual DbSet<ConnectionTypes> ConnectionTypes { get; set; }

    public virtual DbSet<Constants> Constants { get; set; }

    public virtual DbSet<ContractCompanies> ContractCompanies { get; set; }

    public virtual DbSet<ContractTerminalTypes> ContractTerminalTypes { get; set; }

    public virtual DbSet<Contracts> Contracts { get; set; }

    public virtual DbSet<CustodianItem> CustodianItem { get; set; }

    public virtual DbSet<DirectNotification> DirectNotification { get; set; }

    public virtual DbSet<EasierCities> EasierCities { get; set; }

    public virtual DbSet<EasierResponses> EasierResponses { get; set; }

    public virtual DbSet<EasierTickets> EasierTickets { get; set; }

    public virtual DbSet<Employee> Employee { get; set; }

    public virtual DbSet<ErrorLogs> ErrorLogs { get; set; }

    public virtual DbSet<FLMTickets> FLMTickets { get; set; }

    public virtual DbSet<FSS_IntegrationLogs> FSS_IntegrationLogs { get; set; }

    public virtual DbSet<FSS_SubTicketTypes> FSS_SubTicketTypes { get; set; }

    public virtual DbSet<FSS_Terminals> FSS_Terminals { get; set; }

    public virtual DbSet<FSS_TicketStatuses> FSS_TicketStatuses { get; set; }

    public virtual DbSet<FSS_TicketTypes> FSS_TicketTypes { get; set; }

    public virtual DbSet<FoodicsTicket> FoodicsTicket { get; set; }

    public virtual DbSet<GetTerminalImages> GetTerminalImages { get; set; }

    public virtual DbSet<ITS_Cities> ITS_Cities { get; set; }

    public virtual DbSet<ITS_Respons> ITS_Respons { get; set; }

    public virtual DbSet<ITS_Tickets> ITS_Tickets { get; set; }

    public virtual DbSet<Images> Images { get; set; }

    public virtual DbSet<IntegrationType> IntegrationType { get; set; }

    public virtual DbSet<InterSoftRetailers> InterSoftRetailers { get; set; }

    public virtual DbSet<Inventory> Inventory { get; set; }

    public virtual DbSet<InventoryAuditLogItems> InventoryAuditLogItems { get; set; }

    public virtual DbSet<InventoryAuditLogUser> InventoryAuditLogUser { get; set; }

    public virtual DbSet<InventoryAuditLogs> InventoryAuditLogs { get; set; }

    public virtual DbSet<InventoryHistory> InventoryHistory { get; set; }

    public virtual DbSet<InventoryPermissions> InventoryPermissions { get; set; }

    public virtual DbSet<InventoryRolePermissions> InventoryRolePermissions { get; set; }

    public virtual DbSet<InventoryRoles> InventoryRoles { get; set; }

    public virtual DbSet<InventoryTransferDetails> InventoryTransferDetails { get; set; }

    public virtual DbSet<InventoryTransferRequest> InventoryTransferRequest { get; set; }

    public virtual DbSet<InventoryUserRole> InventoryUserRole { get; set; }

    public virtual DbSet<ItemCategory> ItemCategory { get; set; }

    public virtual DbSet<ItemMasterCategory> ItemMasterCategory { get; set; }

    public virtual DbSet<ItemSubCategory> ItemSubCategory { get; set; }

    public virtual DbSet<LoginOTP> LoginOTP { get; set; }

    public virtual DbSet<Lookups> Lookups { get; set; }

    public virtual DbSet<MadaTerminals> MadaTerminals { get; set; }

    public virtual DbSet<MadaValidationFlag> MadaValidationFlag { get; set; }

    public virtual DbSet<MainAreas> MainAreas { get; set; }

    public virtual DbSet<MainCities> MainCities { get; set; }

    public virtual DbSet<MainLocations> MainLocations { get; set; }

    public virtual DbSet<MapPolygon> MapPolygon { get; set; }

    public virtual DbSet<Merchant> Merchant { get; set; }

    public virtual DbSet<MobilePrivilege> MobilePrivilege { get; set; }

    public virtual DbSet<MobileSettings> MobileSettings { get; set; }

    public virtual DbSet<MobileTicketJobOrder> MobileTicketJobOrder { get; set; }

    public virtual DbSet<MobileTicketJobOrder1> MobileTicketJobOrder1 { get; set; }

    public virtual DbSet<MobileTicketsRules> MobileTicketsRules { get; set; }

    public virtual DbSet<Mobile_ChatRoom> Mobile_ChatRoom { get; set; }

    public virtual DbSet<Mobile_TestLocation> Mobile_TestLocation { get; set; }

    public virtual DbSet<NeoleapOTP> NeoleapOTP { get; set; }

    public virtual DbSet<NeoleapTicket> NeoleapTicket { get; set; }

    public virtual DbSet<NetworkProviders> NetworkProviders { get; set; }

    public virtual DbSet<NewAreas> NewAreas { get; set; }

    public virtual DbSet<Notification> Notification { get; set; }

    public virtual DbSet<NotificationHistory> NotificationHistory { get; set; }

    public virtual DbSet<NotificationType> NotificationType { get; set; }

    public virtual DbSet<OPALCities> OPALCities { get; set; }

    public virtual DbSet<OPALResponses> OPALResponses { get; set; }

    public virtual DbSet<OPALTickets> OPALTickets { get; set; }

    public virtual DbSet<OTPConstant> OTPConstant { get; set; }

    public virtual DbSet<Onboarding> Onboarding { get; set; }

    public virtual DbSet<OnboardingOTP> OnboardingOTP { get; set; }

    public virtual DbSet<OtpData> OtpData { get; set; }

    public virtual DbSet<POSApplication> POSApplication { get; set; }

    public virtual DbSet<PageName> PageName { get; set; }

    public virtual DbSet<PaperTicketLog> PaperTicketLog { get; set; }

    public virtual DbSet<Permissions> Permissions { get; set; }

    public virtual DbSet<PulledOutTerminals> PulledOutTerminals { get; set; }

    public virtual DbSet<ReportTemplate> ReportTemplate { get; set; }

    public virtual DbSet<ReportTemplateValue> ReportTemplateValue { get; set; }

    public virtual DbSet<ReportsHistory> ReportsHistory { get; set; }

    public virtual DbSet<RequestOpenTicket> RequestOpenTicket { get; set; }

    public virtual DbSet<RequestTransfareTicket> RequestTransfareTicket { get; set; }

    public virtual DbSet<ResponseClassification> ResponseClassification { get; set; }

    public virtual DbSet<Responses> Responses { get; set; }

    public virtual DbSet<RetailerCategories> RetailerCategories { get; set; }

    public virtual DbSet<RetailerSMSMsgs> RetailerSMSMsgs { get; set; }

    public virtual DbSet<RetailerSubCategories> RetailerSubCategories { get; set; }

    public virtual DbSet<Retailers> Retailers { get; set; }

    public virtual DbSet<SABBCategories> SABBCategories { get; set; }

    public virtual DbSet<SIMProviders> SIMProviders { get; set; }

    public virtual DbSet<SIMs> SIMs { get; set; }

    public virtual DbSet<SLA_Area_Deleted> SLA_Area_Deleted { get; set; }

    public virtual DbSet<SLA_Areas> SLA_Areas { get; set; }

    public virtual DbSet<SLA_Notification> SLA_Notification { get; set; }

    public virtual DbSet<SLA_Response_deleted> SLA_Response_deleted { get; set; }

    public virtual DbSet<SLA_Responses> SLA_Responses { get; set; }

    public virtual DbSet<SPANs> SPANs { get; set; }

    public virtual DbSet<Simulator> Simulator { get; set; }

    public virtual DbSet<SkyBandTicketUpdted> SkyBandTicketUpdted { get; set; }

    public virtual DbSet<SkybandEPOSSubTicketTypes> SkybandEPOSSubTicketTypes { get; set; }

    public virtual DbSet<SkybandEPOSTicketStatuses> SkybandEPOSTicketStatuses { get; set; }

    public virtual DbSet<SkybandEPOSTicketTypes> SkybandEPOSTicketTypes { get; set; }

    public virtual DbSet<SkybandIntegrationLogs> SkybandIntegrationLogs { get; set; }

    public virtual DbSet<SoftwareVersions> SoftwareVersions { get; set; }

    public virtual DbSet<SpareParts> SpareParts { get; set; }

    public virtual DbSet<StoreImages> StoreImages { get; set; }

    public virtual DbSet<Stores> Stores { get; set; }

    public virtual DbSet<TMS> TMS { get; set; }

    public virtual DbSet<TechnicianAreas> TechnicianAreas { get; set; }

    public virtual DbSet<TechnicianDeduction> TechnicianDeduction { get; set; }

    public virtual DbSet<TechnicianTicketType> TechnicianTicketType { get; set; }

    public virtual DbSet<TechniciansLocation> TechniciansLocation { get; set; }

    public virtual DbSet<TempTerminalId> TempTerminalId { get; set; }

    public virtual DbSet<TerminalContract> TerminalContract { get; set; }

    public virtual DbSet<TerminalImages> TerminalImages { get; set; }

    public virtual DbSet<TerminalInvoiceHistories> TerminalInvoiceHistories { get; set; }

    public virtual DbSet<TerminalInvoices> TerminalInvoices { get; set; }

    public virtual DbSet<TerminalOTP> TerminalOTP { get; set; }

    public virtual DbSet<TerminalOwnerShip> TerminalOwnerShip { get; set; }

    public virtual DbSet<TerminalRangeHistories> TerminalRangeHistories { get; set; }

    public virtual DbSet<TerminalRetailerInformation> TerminalRetailerInformation { get; set; }

    public virtual DbSet<TerminalSIM_History> TerminalSIM_History { get; set; }

    public virtual DbSet<TerminalTypeHistories> TerminalTypeHistories { get; set; }

    public virtual DbSet<TerminalTypeSoftwareVersion> TerminalTypeSoftwareVersion { get; set; }

    public virtual DbSet<TerminalTypes> TerminalTypes { get; set; }

    public virtual DbSet<TerminalVerificationData> TerminalVerificationData { get; set; }

    public virtual DbSet<Terminals> Terminals { get; set; }

    public virtual DbSet<TerminalsBase> TerminalsBase { get; set; }

    public virtual DbSet<TerminalsCompanies> TerminalsCompanies { get; set; }

    public virtual DbSet<TerminalsImages> TerminalsImages { get; set; }

    public virtual DbSet<TerminalsPaperQuantity> TerminalsPaperQuantity { get; set; }

    public virtual DbSet<TerminalsRange> TerminalsRange { get; set; }

    public virtual DbSet<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; }

    public virtual DbSet<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; }

    public virtual DbSet<TicketJobOrders> TicketJobOrders { get; set; }

    public virtual DbSet<TicketResponseEmails> TicketResponseEmails { get; set; }

    public virtual DbSet<TicketResponses> TicketResponses { get; set; }

    public virtual DbSet<TicketResponsesLocation> TicketResponsesLocation { get; set; }

    public virtual DbSet<TicketSMSSends> TicketSMSSends { get; set; }

    public virtual DbSet<TicketSpareParts> TicketSpareParts { get; set; }

    public virtual DbSet<TicketStatuses> TicketStatuses { get; set; }

    public virtual DbSet<TicketTypeResponses> TicketTypeResponses { get; set; }

    public virtual DbSet<TicketTypes> TicketTypes { get; set; }

    public virtual DbSet<TicketWrongNumberSMS> TicketWrongNumberSMS { get; set; }

    public virtual DbSet<TicketsCallBack> TicketsCallBack { get; set; }

    public virtual DbSet<TicketsLocation> TicketsLocation { get; set; }

    public virtual DbSet<Ticktes> Ticktes { get; set; }

    public virtual DbSet<UserGroupPage> UserGroupPage { get; set; }

    public virtual DbSet<UserGroups> UserGroups { get; set; }

    public virtual DbSet<UserInventoryPermissions> UserInventoryPermissions { get; set; }

    public virtual DbSet<Users> Users { get; set; }

    public virtual DbSet<UsersToken> UsersToken { get; set; }

    public virtual DbSet<WasslArea> WasslArea { get; set; }

    public virtual DbSet<WasslTickets> WasslTickets { get; set; }

    public virtual DbSet<XTMSTerminal> XTMSTerminal { get; set; }

    public virtual DbSet<jj> jj { get; set; }

    public virtual DbSet<onBoardingAttempt> onBoardingAttempt { get; set; }

    public virtual DbSet<trmInvTemp> trmInvTemp { get; set; }

    public virtual DbSet<vSLA> vSLA { get; set; }

    public virtual DbSet<vTIS> vTIS { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AndroidErrorLogs>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.Property(e => e.DateAndTime).HasMaxLength(50);
            entity.Property(e => e.FileName).HasMaxLength(70);
            entity.Property(e => e.ProjectName).HasMaxLength(50);
        });

        modelBuilder.Entity<AndroidUserSessions>(entity =>
        {
            entity.HasKey(e => e.SessionId);

            entity.Property(e => e.DateTime).HasMaxLength(50);
            entity.Property(e => e.LastActivityDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<Audit>(entity =>
        {
            entity.HasKey(e => e.ActionId).IsClustered(false);

            entity.HasIndex(e => new { e.ActionId, e.ActionCreator, e.ActionType, e.ActionDatetime, e.ActionIDate, e.ActionPage }, "ClusteredIndex-20211104-125358").IsClustered();

            entity.Property(e => e.ActionDatetime).HasMaxLength(50);
            entity.Property(e => e.ActionPage).HasMaxLength(100);
            entity.Property(e => e.ActionType).HasMaxLength(200);
        });

        modelBuilder.Entity<AymakanCities>(entity =>
        {
            entity.Property(e => e.CityArabic).HasMaxLength(50);
            entity.Property(e => e.CityEnglish).HasMaxLength(50);
        });

        modelBuilder.Entity<AymakanResponses>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AymakanResponse");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ReasonCode).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.isHidden).HasDefaultValue(false);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.AymakanResponses)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_AymakanResponse_Response");
        });

        modelBuilder.Entity<AymakanResponsesOldd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AymakanResponses");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.isHidden).HasDefaultValue(false);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.AymakanResponsesOldd)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_AymakanResponses_Responses");
        });

        modelBuilder.Entity<AymakanTickets>(entity =>
        {
            entity.HasIndex(e => e.TicketId, "TicketId");

            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.AymakanCity).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.AymakanTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AymakanTickets_Ticktes");
        });

        modelBuilder.Entity<BARQCities>(entity =>
        {
            entity.Property(e => e.CityArabic).HasMaxLength(50);
            entity.Property(e => e.CityEnglish).HasMaxLength(50);
        });

        modelBuilder.Entity<BARQResponses>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.isHidden).HasDefaultValue(false);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.BARQResponses)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_BARQResponses_Responses");
        });

        modelBuilder.Entity<BARQTickets>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.BARQCity).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.BARQTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BARQTickets_Ticktes");
        });

        modelBuilder.Entity<BankTMSReference>(entity =>
        {
            entity.Property(e => e.ReferenceName).HasMaxLength(10);
        });

        modelBuilder.Entity<Banks>(entity =>
        {
            entity.HasKey(e => e.BankId).IsClustered(false);

            entity.HasIndex(e => new { e.BankId, e.BankName, e.TRSNChar, e.MSP, e.isHidden }, "ClusteredIndex-20211104-125457").IsClustered();

            entity.Property(e => e.BankId).ValueGeneratedNever();
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.TRSNChar).HasMaxLength(5);
        });

        modelBuilder.Entity<BanksLookup>(entity =>
        {
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.BankNameAr).HasMaxLength(50);
            entity.Property(e => e.BankNameEn).HasMaxLength(50);
        });

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.Property(e => e.SendBy).HasMaxLength(50);
        });

        modelBuilder.Entity<ConnectionTypes>(entity =>
        {
            entity.HasKey(e => e.ConnectionTypeId).IsClustered(false);

            entity.HasIndex(e => new { e.ConnectionTypeId, e.ConnectionTypeName }, "ClusteredIndex-20211104-125555").IsClustered();

            entity.Property(e => e.ConnectionTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<Constants>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<ContractCompanies>(entity =>
        {
            entity.HasKey(e => e.ContractCompanyId);

            entity.Property(e => e.ContractCompanyName).HasMaxLength(50);
            entity.Property(e => e.ContractCompanyValue).HasMaxLength(50);
        });

        modelBuilder.Entity<ContractTerminalTypes>(entity =>
        {
            entity.HasKey(e => e.ContractTerminalTypeId).HasName("PK_ContractTerminals");

            entity.Property(e => e.ContractTerminalTypeLeasingValue).HasMaxLength(20);

            entity.HasOne(d => d.Contract).WithMany(p => p.ContractTerminalTypes)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractTerminals_Contracts");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.ContractTerminalTypes)
                .HasForeignKey(d => d.TerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractTerminals_TerminalTypes");
        });

        modelBuilder.Entity<Contracts>(entity =>
        {
            entity.HasKey(e => e.ContractId);

            entity.Property(e => e.ContractBankName).HasMaxLength(20);
            entity.Property(e => e.ContractDate).HasMaxLength(50);
            entity.Property(e => e.ContractMcValue).HasMaxLength(20);
            entity.Property(e => e.ContractRangeOperator).HasMaxLength(20);
            entity.Property(e => e.ContractRef).HasMaxLength(20);
            entity.Property(e => e.ContractType).HasMaxLength(20);
            entity.Property(e => e.ContractUnderWarrantyValue).HasMaxLength(20);
        });

        modelBuilder.Entity<CustodianItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_OnHoldItem");

            entity.Property(e => e.CustodianMobile).HasMaxLength(200);
            entity.Property(e => e.CustodianName).HasMaxLength(200);
            entity.Property(e => e.CustodianPersonContactName).HasMaxLength(200);
            entity.Property(e => e.CustodianReason).HasMaxLength(200);
        });

        modelBuilder.Entity<DirectNotification>(entity =>
        {
            entity.Property(e => e.InsertBy).HasMaxLength(50);
            entity.Property(e => e.NotificationDate).HasMaxLength(50);
        });

        modelBuilder.Entity<EasierCities>(entity =>
        {
            entity.Property(e => e.CityArabic).HasMaxLength(50);
            entity.Property(e => e.CityEnglish).HasMaxLength(50);
        });

        modelBuilder.Entity<EasierResponses>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.EasierResponses)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_EasierResponses_Responses");
        });

        modelBuilder.Entity<EasierTickets>(entity =>
        {
            entity.HasIndex(e => e.TicketId, "TicketId");

            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.EasierCity).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.EasierTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EasierTickets_Ticktes");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.empId).HasName("PK__Employee__AFB3EC0DF4EAC97E");

            entity.Property(e => e.DeptName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.empName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.isActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ErrorLogs>(entity =>
        {
            entity.HasKey(e => e.ErrorId);

            entity.Property(e => e.AssemblyName).HasMaxLength(50);
            entity.Property(e => e.DateTime).HasMaxLength(20);
            entity.Property(e => e.MethodName).HasMaxLength(50);
        });

        modelBuilder.Entity<FLMTickets>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.TicketId });

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreateDate).HasMaxLength(50);
            entity.Property(e => e.CreateTime).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.FLMTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FLMTickets_Ticktes");
        });

        modelBuilder.Entity<FSS_IntegrationLogs>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK_FSS_IntegrationLog");
        });

        modelBuilder.Entity<FSS_SubTicketTypes>(entity =>
        {
            entity.HasKey(e => e.FSS_SubTicketTypeId);

            entity.Property(e => e.FSS_SubTicketTypeId).ValueGeneratedNever();
            entity.Property(e => e.SubTicketTypeDescription).HasMaxLength(100);

            entity.HasOne(d => d.FSS_TicketType).WithMany(p => p.FSS_SubTicketTypes)
                .HasForeignKey(d => d.FSS_TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FSS_SubTicketTypes_FSS_TicketTypes");

            entity.HasOne(d => d.InterSoftTicketType).WithMany(p => p.FSS_SubTicketTypes)
                .HasForeignKey(d => d.InterSoftTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FSS_SubTicketTypes_TicketTypes");
        });

        modelBuilder.Entity<FSS_Terminals>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<FSS_TicketStatuses>(entity =>
        {
            entity.HasKey(e => e.FSS_TicketStatusId);

            entity.Property(e => e.FSS_TicketStatusId).ValueGeneratedNever();
            entity.Property(e => e.FSS_TicketStatusDescription).HasMaxLength(50);
        });

        modelBuilder.Entity<FSS_TicketTypes>(entity =>
        {
            entity.HasKey(e => e.FSS_TicketTypeId).HasName("PK_FSSTicketTypes");

            entity.Property(e => e.FSS_TicketTypeId).ValueGeneratedNever();
            entity.Property(e => e.TicketTypeDescription).HasMaxLength(100);
        });

        modelBuilder.Entity<FoodicsTicket>(entity =>
        {
            entity.HasKey(e => new { e.TicketId, e.ReferanceId });

            entity.Property(e => e.ReferanceId).HasMaxLength(150);
        });

        modelBuilder.Entity<GetTerminalImages>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.TerminalId)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<ITS_Cities>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ITSCities");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CityArabic).HasMaxLength(50);
            entity.Property(e => e.CityEnglish).HasMaxLength(50);
        });

        modelBuilder.Entity<ITS_Respons>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.ITS_Respons)
                .HasForeignKey(d => d.TicketResponseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ITS_Respons_Responses");
        });

        modelBuilder.Entity<ITS_Tickets>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.ITSCity).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.ITS_Tickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ITS_Tickets_Ticktes");
        });

        modelBuilder.Entity<Images>(entity =>
        {
            entity.HasKey(e => e.ImageId).IsClustered(false);

            entity.HasIndex(e => new { e.ImageId, e.CreateBy, e.CreateDateTime, e.IsValid, e.Flag }, "ClusteredIndex-20211104-125801").IsClustered();

            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.Image).HasColumnType("image");
        });

        modelBuilder.Entity<IntegrationType>(entity =>
        {
            entity.Property(e => e.IntegrationTypeName).HasMaxLength(150);
        });

        modelBuilder.Entity<InterSoftRetailers>(entity =>
        {
            entity.HasKey(e => e.InterSoftRetailerId);

            entity.Property(e => e.InterSoftRetailerName).HasMaxLength(50);
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Inventory_Id");

            entity.HasIndex(e => e.ItemRelatedToId, "IX_Inventory_ItemRelatedToId");

            entity.HasIndex(e => e.ItemStatus, "IX_Inventory_ItemStatus");

            entity.HasIndex(e => e.ItemStatus, "IX_Inventory_ItemStatus_Include");

            entity.HasIndex(e => e.iItemTransferDateTime, "IX_Inventory_ItemTransferDateTime");

            entity.HasIndex(e => e.ItemTypeId, "IX_Inventory_ItemTypeId");

            entity.HasIndex(e => e.ItemSN, "UQ_Inventory_ItemSN").IsUnique();

            entity.Property(e => e.ItemOwner).HasMaxLength(50);
            entity.Property(e => e.ItemRelatedToName).HasMaxLength(150);
            entity.Property(e => e.ItemSN).HasMaxLength(50);
            entity.Property(e => e.ItemStatus).HasMaxLength(50);
            entity.Property(e => e.ItemTransferDateTime).HasMaxLength(50);
            entity.Property(e => e.ItemTypeName).HasMaxLength(50);
            entity.Property(e => e.RAKNumber).HasMaxLength(200);

            entity.HasOne(d => d.ItemCategory).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.ItemCategoryId)
                .HasConstraintName("FK_Inventory_ItemCategory");

            entity.HasOne(d => d.ItemMasterCategory).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.ItemMasterCategoryId)
                .HasConstraintName("FK_Inventory_ItemMasterCategory");

            entity.HasOne(d => d.ItemSubCategory).WithMany(p => p.Inventory)
                .HasForeignKey(d => d.ItemSubCategoryId)
                .HasConstraintName("FK_Inventory_ItemSubCategory");
        });

        modelBuilder.Entity<InventoryAuditLogItems>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Inventor__3214EC07A2F28073");

            entity.Property(e => e.ItemSerialNumber).HasMaxLength(50);

            entity.HasOne(d => d.AuditLog).WithMany(p => p.InventoryAuditLogItems)
                .HasForeignKey(d => d.AuditLogId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Audit__2057E151");
        });

        modelBuilder.Entity<InventoryAuditLogUser>(entity =>
        {
            entity.HasOne(d => d.Action).WithMany(p => p.InventoryAuditLogUser)
                .HasForeignKey(d => d.ActionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryAuditLogUser_InventoryAuditLogs");

            entity.HasOne(d => d.user).WithMany(p => p.InventoryAuditLogUser)
                .HasForeignKey(d => d.userId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryAuditLogUser_Users");
        });

        modelBuilder.Entity<InventoryAuditLogs>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Inventor__3214EC07441F846E");

            entity.Property(e => e.ActionDateTime).HasMaxLength(100);
            entity.Property(e => e.ActionName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ActionType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ControllerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.ItemSerialNumber).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.InventoryAuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_InventoryAuditLogs_Users");
        });

        modelBuilder.Entity<InventoryHistory>(entity =>
        {
            entity.Property(e => e.HistoryDateTime).HasMaxLength(50);
            entity.Property(e => e.ItemRelatedToName).HasMaxLength(150);
            entity.Property(e => e.ItemSN).HasMaxLength(50);
        });

        modelBuilder.Entity<InventoryPermissions>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__Inventor__EFA6FB2F6A25C754");

            entity.Property(e => e.PermissionName).HasMaxLength(200);
            entity.Property(e => e.isActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<InventoryRolePermissions>(entity =>
        {
            entity.HasKey(e => e.RolePermissionId);

            entity.HasOne(d => d.Permission).WithMany(p => p.InventoryRolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRolePermissions_InventoryPermissions1");

            entity.HasOne(d => d.Role).WithMany(p => p.InventoryRolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRolePermissions_InventoryRoles1");
        });

        modelBuilder.Entity<InventoryRoles>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Inventor__8AFACE1A02DD2CB4");

            entity.Property(e => e.RoleName).HasMaxLength(200);
            entity.Property(e => e.isActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<InventoryTransferDetails>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_InventoryTransferDetails_1");

            entity.Property(e => e.ItemSN).HasMaxLength(50);

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryTransferDetails)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryTransferDetails_Inventory_Id");

            entity.HasOne(d => d.Request).WithMany(p => p.InventoryTransferDetails)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryTransferDetails_InventoryTransferRequest");
        });

        modelBuilder.Entity<InventoryTransferRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.Property(e => e.CreatedDate).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(350);
        });

        modelBuilder.Entity<InventoryUserRole>(entity =>
        {
            entity.HasOne(d => d.Role).WithMany(p => p.InventoryUserRole)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryUserRole_InventoryRoles");

            entity.HasOne(d => d.User).WithMany(p => p.InventoryUserRole)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryUserRole_Users");
        });

        modelBuilder.Entity<ItemCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ItemTypes");

            entity.Property(e => e.CategoryName).HasMaxLength(50);

            entity.HasOne(d => d.MasterCategory).WithMany(p => p.ItemCategory)
                .HasForeignKey(d => d.MasterCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemTypes_ItemCategories");
        });

        modelBuilder.Entity<ItemMasterCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ItemCategories");

            entity.Property(e => e.MasterCategoryName).HasMaxLength(50);
        });

        modelBuilder.Entity<ItemSubCategory>(entity =>
        {
            entity.Property(e => e.SubCategoryName).HasMaxLength(50);

            entity.HasOne(d => d.Category).WithMany(p => p.ItemSubCategory)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemSubCategory_ItemCategory");
        });

        modelBuilder.Entity<LoginOTP>(entity =>
        {
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.ExpiryTime).HasColumnType("datetime");
            entity.Property(e => e.OtpCode).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.LoginOTP)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoginOTP_Users");
        });

        modelBuilder.Entity<Lookups>(entity =>
        {
            entity.Property(e => e.LookupName).HasMaxLength(50);
            entity.Property(e => e.LookupValue).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<MadaTerminals>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
        });

        modelBuilder.Entity<MadaValidationFlag>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<MainAreas>(entity =>
        {
            entity.HasKey(e => e.MainAreaId).IsClustered(false);

            entity.HasIndex(e => new { e.MainAreaId, e.MainAreaName, e.MainCityId, e.SLA_AreaId, e.isHidden, e.isMain, e.SLA_Name }, "ClusteredIndex-20211104-125925").IsClustered();

            entity.Property(e => e.MainAreaName).HasMaxLength(50);
            entity.Property(e => e.SLA_Name).HasMaxLength(50);
            entity.Property(e => e.isHidden).HasDefaultValue(false);
            entity.Property(e => e.isMain).HasDefaultValue(false);

            entity.HasOne(d => d.MainCity).WithMany(p => p.MainAreas)
                .HasForeignKey(d => d.MainCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MainAreas_MainCities");

            entity.HasOne(d => d.SLA_Area).WithMany(p => p.MainAreas)
                .HasForeignKey(d => d.SLA_AreaId)
                .HasConstraintName("FK_MainAreas_SLA_Areas");
        });

        modelBuilder.Entity<MainCities>(entity =>
        {
            entity.HasKey(e => e.MainCityId).IsClustered(false);

            entity.HasIndex(e => new { e.MainCityId, e.MainCityName, e.MainLocationId, e.isHidden }, "ClusteredIndex-20211104-130023").IsClustered();

            entity.Property(e => e.MainCityName).HasMaxLength(50);

            entity.HasOne(d => d.MainLocation).WithMany(p => p.MainCities)
                .HasForeignKey(d => d.MainLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MainCities_MainLocations");
        });

        modelBuilder.Entity<MainLocations>(entity =>
        {
            entity.HasKey(e => e.MainLocationId);

            entity.Property(e => e.MainLocationName).HasMaxLength(50);
        });

        modelBuilder.Entity<MapPolygon>(entity =>
        {
            entity.Property(e => e.PolygonName).HasMaxLength(100);

            entity.HasOne(d => d.MainArea).WithMany(p => p.MapPolygon)
                .HasForeignKey(d => d.MainAreaId)
                .HasConstraintName("FK_MapPolygon_MainAreas");
        });

        modelBuilder.Entity<Merchant>(entity =>
        {
            entity.Property(e => e.MerchantEmail).HasMaxLength(50);
            entity.Property(e => e.MerchantMobile).HasMaxLength(50);
            entity.Property(e => e.MerchantName).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
        });

        modelBuilder.Entity<MobilePrivilege>(entity =>
        {
            entity.Property(e => e.AllowAddResponse).HasDefaultValue(false);
            entity.Property(e => e.AllowGenerateQR).HasDefaultValue(false);
            entity.Property(e => e.AllowOpenTicket).HasDefaultValue(false);
            entity.Property(e => e.AllowShowTerminalDetails).HasDefaultValue(false);
            entity.Property(e => e.AllowShowTerminalImageHistory).HasDefaultValue(false);
            entity.Property(e => e.AllowShowTicketHistory).HasDefaultValue(false);
            entity.Property(e => e.AllowShowTicketList).HasDefaultValue(false);
            entity.Property(e => e.AllowTransferTicket).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.MobilePrivilege)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MobilePrivilege_MobilePrivilege");
        });

        modelBuilder.Entity<MobileSettings>(entity =>
        {
            entity.Property(e => e.SettingKey).HasMaxLength(50);
            entity.Property(e => e.SettingValue).HasMaxLength(50);
        });

        modelBuilder.Entity<MobileTicketJobOrder>(entity =>
        {
            entity.ToTable("MobileTicketJobOrder", "db_ddladmin");
        });

        modelBuilder.Entity<MobileTicketJobOrder1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MobileTicketJobOrder_1");

            entity.ToTable("MobileTicketJobOrder");

            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.JobOrderFilePath).HasMaxLength(300);
            entity.Property(e => e.isDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<Mobile_ChatRoom>(entity =>
        {
            entity.Property(e => e.CurrentUser).HasMaxLength(50);
            entity.Property(e => e.ResiverUser).HasMaxLength(50);
            entity.Property(e => e.sDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<Mobile_TestLocation>(entity =>
        {
            entity.Property(e => e.location).HasMaxLength(100);
        });

        modelBuilder.Entity<NeoleapOTP>(entity =>
        {
            entity.Property(e => e.CreatedDatetime).HasMaxLength(50);
            entity.Property(e => e.OTP).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NeoleapOTP)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NeoleapOTP_Users");

            entity.HasOne(d => d.Terminal).WithMany(p => p.NeoleapOTP)
                .HasForeignKey(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NeoleapOTP_Terminals");
        });

        modelBuilder.Entity<NeoleapTicket>(entity =>
        {
            entity.HasKey(e => new { e.TicketId, e.ReferanceId });

            entity.Property(e => e.ReferanceId).HasMaxLength(150);
            entity.Property(e => e.NeoLeapCaseNumber).HasMaxLength(50);
            entity.Property(e => e.OTP).HasMaxLength(50);
        });

        modelBuilder.Entity<NetworkProviders>(entity =>
        {
            entity.HasKey(e => e.NetworkProviderId);

            entity.Property(e => e.NetworkProviderName).HasMaxLength(50);
        });

        modelBuilder.Entity<NewAreas>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.AreaName).HasMaxLength(50);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.CreatedTime).HasMaxLength(50);
            entity.Property(e => e.Duration).HasDefaultValue(60);
            entity.Property(e => e.LastAppearanceTime).HasMaxLength(50);
            entity.Property(e => e.isActive).HasDefaultValue(true);

            entity.HasOne(d => d.TypeNavigation).WithMany(p => p.Notification)
                .HasForeignKey(d => d.Type)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_NotificationType");

            entity.HasOne(d => d.User).WithMany(p => p.Notification)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Notification_Users");
        });

        modelBuilder.Entity<NotificationHistory>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.NotificationDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<NotificationType>(entity =>
        {
            entity.Property(e => e.Type).HasMaxLength(10);
        });

        modelBuilder.Entity<OPALCities>(entity =>
        {
            entity.Property(e => e.CityArabic).HasMaxLength(50);
            entity.Property(e => e.CityEnglish).HasMaxLength(50);
        });

        modelBuilder.Entity<OPALResponses>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.isHidden).HasDefaultValue(false);

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.OPALResponses)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_OPALResponses_Responses");
        });

        modelBuilder.Entity<OPALTickets>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.OPALCity).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.OPALTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OPALTickets_Ticktes");
        });

        modelBuilder.Entity<OTPConstant>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.TRSN).HasMaxLength(50);
        });

        modelBuilder.Entity<Onboarding>(entity =>
        {
            entity.Property(e => e.BankReferancNumber).HasMaxLength(50);
            entity.Property(e => e.CRNumber).HasMaxLength(50);
            entity.Property(e => e.CompleteDate).HasMaxLength(50);
            entity.Property(e => e.ContactBy).HasMaxLength(50);
            entity.Property(e => e.ContactName).HasMaxLength(50);
            entity.Property(e => e.CustmerUpdateDataDate).HasMaxLength(50);
            entity.Property(e => e.CustomerRemark).HasMaxLength(250);
            entity.Property(e => e.InsertDate).HasMaxLength(50);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.RetailerBankCoordinator).HasMaxLength(50);
            entity.Property(e => e.RetailerBankId).HasMaxLength(50);
            entity.Property(e => e.RetailerName).HasMaxLength(150);
            entity.Property(e => e.SMSSendDate).HasMaxLength(50);
            entity.Property(e => e.SubCategory).HasMaxLength(50);
            entity.Property(e => e.TRSN).HasMaxLength(50);
            entity.Property(e => e.Telephone).HasMaxLength(50);
            entity.Property(e => e.TerminalClass).HasMaxLength(50);
            entity.Property(e => e.TerminalCoorX).HasMaxLength(20);
            entity.Property(e => e.TerminalCoorY).HasMaxLength(20);
            entity.Property(e => e.TicketBankRequestNo).HasMaxLength(50);
            entity.Property(e => e.installationDate).HasMaxLength(50);
            entity.Property(e => e.installationTime).HasMaxLength(50);

            entity.HasOne(d => d.ConnectionType).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.ConnectionType_Id)
                .HasConstraintName("FK_Onboarding_ConnectionTypes");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.OnboardingCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_Onboarding_Users");

            entity.HasOne(d => d.InstalledByNavigation).WithMany(p => p.OnboardingInstalledByNavigation)
                .HasForeignKey(d => d.InstalledBy)
                .HasConstraintName("FK_Onboarding_Users1");

            entity.HasOne(d => d.IntegrationType).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.IntegrationType_Id)
                .HasConstraintName("FK_Onboarding_IntegrationType");

            entity.HasOne(d => d.Network).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.Network_Id)
                .HasConstraintName("FK_Onboarding_NetworkProviders");

            entity.HasOne(d => d.SoftwareVersion).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.SoftwareVersion_Id)
                .HasConstraintName("FK_Onboarding_SoftwareVersions");

            entity.HasOne(d => d.SpanType).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.SpanType_Id)
                .HasConstraintName("FK_Onboarding_SPANs");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.TerminalType_Id)
                .HasConstraintName("FK_Onboarding_TerminalTypes");

            entity.HasOne(d => d.TicketType).WithMany(p => p.Onboarding)
                .HasForeignKey(d => d.TicketTypeId)
                .HasConstraintName("FK_Onboarding_Banks");
        });

        modelBuilder.Entity<OnboardingOTP>(entity =>
        {
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.ExpiryTime).HasColumnType("datetime");
            entity.Property(e => e.OtpCode).HasMaxLength(10);
        });

        modelBuilder.Entity<OtpData>(entity =>
        {
            entity.HasKey(e => e.OtpId).IsClustered(false);

            entity.HasIndex(e => new { e.OtpId, e.TerminalId, e.TRSN, e.MoblieNumber, e.OtpCode, e.CreatedDateTime, e.CreatedBy, e.isSend }, "ClusteredIndex-20211104-095219").IsClustered();

            entity.Property(e => e.CreatedDateTime).HasMaxLength(50);
            entity.Property(e => e.MoblieNumber).HasMaxLength(50);
            entity.Property(e => e.OtpCode).HasMaxLength(50);
            entity.Property(e => e.TRSN).HasMaxLength(50);
            entity.Property(e => e.TerminalActivationStatus).HasDefaultValue(0);
            entity.Property(e => e.TerminalSerialNo).HasMaxLength(50);
            entity.Property(e => e.isSend).HasDefaultValue(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.OtpData)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_OtpData_Users");
        });

        modelBuilder.Entity<POSApplication>(entity =>
        {
            entity.Property(e => e.SoftwareVersionName).HasMaxLength(50);
        });

        modelBuilder.Entity<PageName>(entity =>
        {
            entity.HasKey(e => e.pageId);

            entity.Property(e => e.pageName).HasMaxLength(100);
        });

        modelBuilder.Entity<PaperTicketLog>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(150);
            entity.Property(e => e.BankRequestNo).HasMaxLength(50);
            entity.Property(e => e.ContactName).HasMaxLength(50);
            entity.Property(e => e.ContactNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasMaxLength(50);

            entity.HasOne(d => d.Terminal).WithMany(p => p.PaperTicketLog)
                .HasForeignKey(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaperTicketLog_Terminals");

            entity.HasOne(d => d.TicketType).WithMany(p => p.PaperTicketLog)
                .HasForeignKey(d => d.TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaperTicketLog_TicketTypes");
        });

        modelBuilder.Entity<Permissions>(entity =>
        {
            entity.HasKey(e => e.PermissionId);

            entity.HasIndex(e => e.PermissionName, "UQ_Permissions_PermissionName").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(400);
            entity.Property(e => e.PermissionName).HasMaxLength(128);
        });

        modelBuilder.Entity<PulledOutTerminals>(entity =>
        {
            entity.HasKey(e => e.PulledOutId);

            entity.Property(e => e.PulledOutDate).HasMaxLength(50);
            entity.Property(e => e.SIM_SN).HasMaxLength(50);
            entity.Property(e => e.TerminalSerialNo).HasMaxLength(50);

            entity.HasOne(d => d.Terminal).WithMany(p => p.PulledOutTerminals)
                .HasForeignKey(d => d.TerminalId)
                .HasConstraintName("FK_PulledOutTerminals_Terminals");

            entity.HasOne(d => d.Ticket).WithMany(p => p.PulledOutTerminals)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK_PulledOutTerminals_Ticktes");
        });

        modelBuilder.Entity<ReportTemplate>(entity =>
        {
            entity.Property(e => e.CreateDate).HasMaxLength(50);
            entity.Property(e => e.FromDate).HasMaxLength(50);
            entity.Property(e => e.RamadanTiming).HasDefaultValue(false);
            entity.Property(e => e.ReportName).HasMaxLength(100);
            entity.Property(e => e.SANID).HasMaxLength(50);
            entity.Property(e => e.TemplateName).HasMaxLength(100);
            entity.Property(e => e.ToDate).HasMaxLength(50);
            entity.Property(e => e.terminalIsActive).HasDefaultValue(false);

            entity.HasOne(d => d.Area).WithMany(p => p.ReportTemplate)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_ReportTemplate_MainAreas");

            entity.HasOne(d => d.City).WithMany(p => p.ReportTemplate)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK_MainCities_ReportTemplate");

            entity.HasOne(d => d.Location).WithMany(p => p.ReportTemplate)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_MainLocations_ReportTemplate");

            entity.HasOne(d => d.TicketType).WithMany(p => p.ReportTemplate)
                .HasForeignKey(d => d.TicketTypeId)
                .HasConstraintName("FK_ReportTemplate_TicketTypes");

            entity.HasOne(d => d.User).WithMany(p => p.ReportTemplate)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportTemplate_Users");
        });

        modelBuilder.Entity<ReportTemplateValue>(entity =>
        {
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.ReportTemplate).WithMany(p => p.ReportTemplateValue)
                .HasForeignKey(d => d.ReportTemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportTemplateValue_ReportTemplate");
        });

        modelBuilder.Entity<ReportsHistory>(entity =>
        {
            entity.Property(e => e.CreateDate).HasMaxLength(50);
            entity.Property(e => e.FileName).HasMaxLength(150);
            entity.Property(e => e.ReportLink).HasMaxLength(250);

            entity.HasOne(d => d.User).WithMany(p => p.ReportsHistory)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportsHistory_Users");
        });

        modelBuilder.Entity<RequestOpenTicket>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.Property(e => e.TicketBankRequestNo).HasMaxLength(50);
            entity.Property(e => e.TicketContactBy).HasMaxLength(50);
            entity.Property(e => e.TicketContactExtraTelephone).HasMaxLength(50);
            entity.Property(e => e.TicketContactName).HasMaxLength(50);
            entity.Property(e => e.TicketContactTelephone).HasMaxLength(50);
            entity.Property(e => e.TicketCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketPriority).HasMaxLength(10);
            entity.Property(e => e.TicketRemark).HasMaxLength(50);
        });

        modelBuilder.Entity<RequestTransfareTicket>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.Property(e => e.CreateDate).HasMaxLength(250);
            entity.Property(e => e.Remark).HasMaxLength(250);

            entity.HasOne(d => d.Area).WithMany(p => p.RequestTransfareTicket)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_RequestTransfareTicket_MainAreas");

            entity.HasOne(d => d.Ticket).WithMany(p => p.RequestTransfareTicket)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequestTransfareTicket_Ticktes");

            entity.HasOne(d => d.TransfareToNavigation).WithMany(p => p.RequestTransfareTicket)
                .HasForeignKey(d => d.TransfareTo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequestTransfareTicket_Users");
        });

        modelBuilder.Entity<ResponseClassification>(entity =>
        {
            entity.Property(e => e.ResponseClassification1)
                .HasMaxLength(50)
                .HasColumnName("ResponseClassification");
        });

        modelBuilder.Entity<Responses>(entity =>
        {
            entity.HasKey(e => e.ResponseId).IsClustered(false);

            entity.HasIndex(e => new { e.ResponseId, e.ResponseName, e.TicketStatusId, e.SLAResponseId, e.ResponseClassification, e.isHidden, e.SLAResponse, e.updateTicketCreateDate, e.isShortCloseResponse }, "ClusteredIndex-20211104-130502").IsClustered();

            entity.Property(e => e.ResponseClassification).HasMaxLength(100);
            entity.Property(e => e.ResponseName).HasMaxLength(150);
            entity.Property(e => e.SLAResponse).HasMaxLength(50);

            entity.HasOne(d => d.SLAResponseNavigation).WithMany(p => p.Responses)
                .HasForeignKey(d => d.SLAResponseId)
                .HasConstraintName("FK_Responses_SLA_Responses");

            entity.HasOne(d => d.TicketStatus).WithMany(p => p.Responses)
                .HasForeignKey(d => d.TicketStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Responses_TicketStatuses");
        });

        modelBuilder.Entity<RetailerCategories>(entity =>
        {
            entity.HasKey(e => e.RetailerCategoryId)
                .HasName("PK_RetailerCategories_1")
                .IsClustered(false);

            entity.HasIndex(e => new { e.RetailerCategoryId, e.RetailerCategoryName, e.RetailerCategoryCluster }, "ClusteredIndex-20211104-130605").IsClustered();

            entity.Property(e => e.RetailerCategoryId).ValueGeneratedNever();
            entity.Property(e => e.RetailerCategoryCluster).HasMaxLength(20);
            entity.Property(e => e.RetailerCategoryName).HasMaxLength(200);
        });

        modelBuilder.Entity<RetailerSMSMsgs>(entity =>
        {
            entity.HasKey(e => e.SMSId).HasName("PK_RetailerSMSList");

            entity.Property(e => e.MobileNo).HasMaxLength(20);
        });

        modelBuilder.Entity<RetailerSubCategories>(entity =>
        {
            entity.HasKey(e => e.RetailerSubCategoryId);

            entity.Property(e => e.RetailerSubCategoryId).ValueGeneratedNever();
            entity.Property(e => e.RetailerSubCategoryName).HasMaxLength(200);

            entity.HasOne(d => d.RetailerCategory).WithMany(p => p.RetailerSubCategories)
                .HasForeignKey(d => d.RetailerCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerSubCategories_RetailerCategories");
        });

        modelBuilder.Entity<Retailers>(entity =>
        {
            entity.HasKey(e => e.RetailerId);

            entity.HasIndex(e => new { e.RetailerId, e.MainAreaId, e.RetailerName, e.RetailerContactName, e.RetailerMobile, e.RetailerTelephone, e.RetailerExtraTelephone }, "NonClusteredIndex-20211007-111928");

            entity.HasIndex(e => e.MainAreaId, "test3");

            entity.Property(e => e.BranchNo).HasMaxLength(200);
            entity.Property(e => e.CRNumber).HasMaxLength(150);
            entity.Property(e => e.RetailerBankCoordinator).HasMaxLength(50);
            entity.Property(e => e.RetailerContactName).HasMaxLength(50);
            entity.Property(e => e.RetailerExtraTelephone).HasMaxLength(50);
            entity.Property(e => e.RetailerFax).HasMaxLength(50);
            entity.Property(e => e.RetailerMobile).HasMaxLength(50);
            entity.Property(e => e.RetailerName).HasMaxLength(150);
            entity.Property(e => e.RetailerTelephone).HasMaxLength(50);

            entity.HasOne(d => d.MainArea).WithMany(p => p.Retailers)
                .HasForeignKey(d => d.MainAreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Retailers_MainAreas");
        });

        modelBuilder.Entity<SABBCategories>(entity =>
        {
            entity.Property(e => e.CategoryName).HasMaxLength(250);
        });

        modelBuilder.Entity<SIMProviders>(entity =>
        {
            entity.HasKey(e => e.SIMProviderId);

            entity.Property(e => e.SIMProviderName).HasMaxLength(50);

            entity.HasOne(d => d.NetworkProvider).WithMany(p => p.SIMProviders)
                .HasForeignKey(d => d.NetworkProviderId)
                .HasConstraintName("FK_SIMProviders_NetworkProviders");
        });

        modelBuilder.Entity<SIMs>(entity =>
        {
            entity.HasKey(e => e.SIMId).IsClustered(false);

            entity.HasIndex(e => new { e.SIMId, e.SimProviderId, e.MainCityId, e.AccountNo, e.SerialNo, e.Date, e.iDate, e.PersonalContact, e.MobileNo, e.NewSerialNo }, "ClusteredIndex-20211104-150224").IsClustered();

            entity.HasIndex(e => e.SIMId, "IX_SIMs_SIMId");

            entity.HasIndex(e => e.SerialNo, "IX_SIMs_SerialNo");

            entity.HasIndex(e => e.SerialNo, "IX_SIMs_SerialNo_Unique")
                .IsUnique()
                .HasFilter("([SerialNo] IS NOT NULL AND [SerialNo]<>'')");

            entity.Property(e => e.AccountNo).HasMaxLength(50);
            entity.Property(e => e.Date).HasMaxLength(50);
            entity.Property(e => e.NewSerialNo).HasMaxLength(50);
            entity.Property(e => e.PersonalContact).HasMaxLength(50);
            entity.Property(e => e.SerialNo).HasMaxLength(50);

            entity.HasOne(d => d.MainCity).WithMany(p => p.SIMs)
                .HasForeignKey(d => d.MainCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIMs_MainCities");

            entity.HasOne(d => d.SimProvider).WithMany(p => p.SIMs)
                .HasForeignKey(d => d.SimProviderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SIMs_SIMProviders");
        });

        modelBuilder.Entity<SLA_Area_Deleted>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Area_Name).HasMaxLength(50);
            entity.Property(e => e.SLA_Name).HasMaxLength(50);
        });

        modelBuilder.Entity<SLA_Areas>(entity =>
        {
            entity.HasKey(e => e.SLA_AreaId);

            entity.HasIndex(e => e.SLA_AreaId, "SLA_Area_Unq").IsUnique();

            entity.Property(e => e.SLA_AreaName).HasMaxLength(50);
        });

        modelBuilder.Entity<SLA_Notification>(entity =>
        {
            entity.HasKey(e => e.TicketId);

            entity.Property(e => e.TicketId).ValueGeneratedNever();
            entity.Property(e => e.TicketCreateDate).HasMaxLength(50);
            entity.Property(e => e.TicketSLAMaxDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<SLA_Response_deleted>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Response_Name).HasMaxLength(200);
            entity.Property(e => e.SLA_Name).HasMaxLength(50);
        });

        modelBuilder.Entity<SLA_Responses>(entity =>
        {
            entity.HasKey(e => e.SLA_ResponseId);

            entity.HasIndex(e => e.SLA_ResponseName, "SLAResponseUnq").IsUnique();

            entity.Property(e => e.SLA_ResponseName).HasMaxLength(50);
        });

        modelBuilder.Entity<SPANs>(entity =>
        {
            entity.HasKey(e => e.SPANId);

            entity.Property(e => e.SPANName).HasMaxLength(50);
        });

        modelBuilder.Entity<Simulator>(entity =>
        {
            entity.Property(e => e.CreateDatetime).HasMaxLength(30);
            entity.Property(e => e.TRSN).HasMaxLength(10);

            entity.HasOne(d => d.User).WithMany(p => p.Simulator)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Simulator_Users");
        });

        modelBuilder.Entity<SkyBandTicketUpdted>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<SkybandEPOSSubTicketTypes>(entity =>
        {
            entity.HasKey(e => e.EPOS_SubTicketTypeId);

            entity.Property(e => e.EPOS_SubTicketTypeId).ValueGeneratedNever();
            entity.Property(e => e.SubTicketTypeDescription).HasMaxLength(100);

            entity.HasOne(d => d.EPOS_TicketType).WithMany(p => p.SkybandEPOSSubTicketTypes)
                .HasForeignKey(d => d.EPOS_TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SkybandEPOSSubTicketTypes_SkybandEPOSTicketTypes");

            entity.HasOne(d => d.InterSoftTicketType).WithMany(p => p.SkybandEPOSSubTicketTypes)
                .HasForeignKey(d => d.InterSoftTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SkybandEPOSSubTicketTypes_TicketTypes");
        });

        modelBuilder.Entity<SkybandEPOSTicketStatuses>(entity =>
        {
            entity.HasKey(e => e.EPOS_TicketStatusId);

            entity.Property(e => e.EPOS_TicketStatusId).ValueGeneratedNever();
            entity.Property(e => e.EPOS_TicketStatusDescription).HasMaxLength(50);
        });

        modelBuilder.Entity<SkybandEPOSTicketTypes>(entity =>
        {
            entity.HasKey(e => e.EPOS_TicketTypeId);

            entity.Property(e => e.EPOS_TicketTypeId).ValueGeneratedNever();
            entity.Property(e => e.TicketTypeDescription).HasMaxLength(100);
        });

        modelBuilder.Entity<SkybandIntegrationLogs>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK_SkybandIntegrationLog");
        });

        modelBuilder.Entity<SoftwareVersions>(entity =>
        {
            entity.HasKey(e => e.SoftwareVersionId);

            entity.Property(e => e.SoftwareVersionName).HasMaxLength(50);
        });

        modelBuilder.Entity<SpareParts>(entity =>
        {
            entity.HasKey(e => e.SparePartId);

            entity.HasIndex(e => e.SparePartCode, "DF_SpareParts_SparePartCode").IsUnique();

            entity.Property(e => e.SparePartId).ValueGeneratedNever();
            entity.Property(e => e.SparePartCode).HasMaxLength(50);
            entity.Property(e => e.SparePartDesc).HasMaxLength(50);
            entity.Property(e => e.SparePartIsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<StoreImages>(entity =>
        {
            entity.HasKey(e => e.TicketStoreImageId);

            entity.Property(e => e.CreatedDate).HasMaxLength(50);
            entity.Property(e => e.ImageType).HasMaxLength(50);

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.StoreImages)
                .HasForeignKey(d => d.CreatedById)
                .HasConstraintName("FK_StoreImages_Users");

            entity.HasOne(d => d.Ticket).WithMany(p => p.StoreImages)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StoreImages_Ticktes");
        });

        modelBuilder.Entity<Stores>(entity =>
        {
            entity.HasKey(e => e.StoreId);

            entity.Property(e => e.StoreName).HasMaxLength(50);

            entity.HasOne(d => d.StoreKeeper).WithMany(p => p.Stores)
                .HasForeignKey(d => d.StoreKeeperId)
                .HasConstraintName("FK_Stores_Users");
        });

        modelBuilder.Entity<TMS>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Scheduled_Download_Time)
                .HasColumnType("datetime")
                .HasColumnName("Scheduled Download Time");
        });

        modelBuilder.Entity<TechnicianAreas>(entity =>
        {
            entity.HasKey(e => new { e.TechnicianId, e.AreaId });

            entity.HasOne(d => d.Technician).WithMany(p => p.TechnicianAreas)
                .HasForeignKey(d => d.TechnicianId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TechnicianAreas_Users");
        });

        modelBuilder.Entity<TechnicianDeduction>(entity =>
        {
            entity.HasKey(e => e.DeductionId);

            entity.Property(e => e.DeductionDate).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(300);
            entity.Property(e => e.ShowInReport).HasDefaultValue(true);
        });

        modelBuilder.Entity<TechnicianTicketType>(entity =>
        {
            entity.HasOne(d => d.Area).WithMany(p => p.TechnicianTicketType)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TechnicianTicketType_MainAreas");

            entity.HasOne(d => d.Technician).WithMany(p => p.TechnicianTicketType)
                .HasForeignKey(d => d.TechnicianId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TechnicianTicketType_Users");

            entity.HasOne(d => d.TicketType).WithMany(p => p.TechnicianTicketType)
                .HasForeignKey(d => d.TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TechnicianTicketType_TicketTypes");
        });

        modelBuilder.Entity<TechniciansLocation>(entity =>
        {
            entity.Property(e => e.CoorX).HasMaxLength(20);
            entity.Property(e => e.CoorY).HasMaxLength(20);
            entity.Property(e => e.DateTime).HasMaxLength(50);

            entity.HasOne(d => d.Technician).WithMany(p => p.TechniciansLocation)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("FK_TechniciansLocation_Users");
        });

        modelBuilder.Entity<TempTerminalId>(entity =>
        {
            entity.Property(e => e.SimSN).HasMaxLength(50);
            entity.Property(e => e.TerminalSN).HasMaxLength(50);
        });

        modelBuilder.Entity<TerminalContract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TerminalContract_1");

            entity.Property(e => e.Bank_Name).HasMaxLength(50);
            entity.Property(e => e.Contract_Date).HasMaxLength(50);
            entity.Property(e => e.Contract_Type).HasMaxLength(50);
            entity.Property(e => e.Installation_Date).HasMaxLength(50);
            entity.Property(e => e.Invoice_Number).HasMaxLength(50);
            entity.Property(e => e.PoNumber).HasMaxLength(50);
            entity.Property(e => e.Terminal_Is_Active)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Terminal_Status).HasMaxLength(50);

            entity.HasOne(d => d.Terminal).WithMany(p => p.TerminalContract)
                .HasForeignKey(d => d.Terminal_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalContract_TerminalContract");
        });

        modelBuilder.Entity<TerminalImages>(entity =>
        {
            entity.HasKey(e => e.TerminalId).IsClustered(false);

            entity.HasIndex(e => new { e.TerminalId, e.CreateBy, e.CreateDateTime, e.EditBy, e.EditDateTime, e.Flag }, "ClusteredIndex-20211104-131138").IsClustered();

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.EditDateTime).HasMaxLength(50);
            entity.Property(e => e.Flag).HasDefaultValue(0);
            entity.Property(e => e.Image1).HasColumnType("image");
            entity.Property(e => e.Image2).HasColumnType("image");
            entity.Property(e => e.Image3).HasColumnType("image");
        });

        modelBuilder.Entity<TerminalInvoiceHistories>(entity =>
        {
            entity.HasKey(e => e.TerminalInvoiceHistoryId);

            entity.Property(e => e.TerminalInvoiceHistoryCreatedDate).HasMaxLength(20);
            entity.Property(e => e.TerminalInvoiceHistoryDate).HasMaxLength(20);
            entity.Property(e => e.TerminalInvoiceHistoryNo).HasMaxLength(50);
            entity.Property(e => e.TerminalInvoiceHistoryPONo).HasMaxLength(20);
            entity.Property(e => e.TerminalInvoiceHistoryTerminalType).HasMaxLength(50);

            entity.HasOne(d => d.Bank).WithMany(p => p.TerminalInvoiceHistories)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalInvoiceHistories_Banks");
        });

        modelBuilder.Entity<TerminalInvoices>(entity =>
        {
            entity.HasKey(e => e.TerminalInvoiceId);

            entity.Property(e => e.TerminalInvoiceDate).HasMaxLength(20);
            entity.Property(e => e.TerminalInvoiceNo).HasMaxLength(50);
            entity.Property(e => e.TerminalInvoicePONo)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.HasOne(d => d.Terminal).WithMany(p => p.TerminalInvoices)
                .HasForeignKey(d => d.TerminalId)
                .HasConstraintName("FK_TerminalInvoices_Terminals");
        });

        modelBuilder.Entity<TerminalOTP>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.OTP).HasMaxLength(50);
        });

        modelBuilder.Entity<TerminalOwnerShip>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<TerminalRangeHistories>(entity =>
        {
            entity.HasKey(e => e.TerminalRangeHistoryId);

            entity.Property(e => e.TerminalRangeHistoryCreateDate).HasMaxLength(20);

            entity.HasOne(d => d.SPAN).WithMany(p => p.TerminalRangeHistories)
                .HasForeignKey(d => d.SPANId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalRangeHistories_SPANs");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.TerminalRangeHistories)
                .HasForeignKey(d => d.TerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalRangeHistories_TerminalTypes");
        });

        modelBuilder.Entity<TerminalRetailerInformation>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.CablingStatus).HasMaxLength(20);
            entity.Property(e => e.CustomerGuide).HasMaxLength(20);
            entity.Property(e => e.RetailerCategoryCluster).HasMaxLength(50);
            entity.Property(e => e.SecurityShield).HasMaxLength(20);
            entity.Property(e => e.Stickers).HasMaxLength(20);
            entity.Property(e => e.TermianlServiceType).HasMaxLength(50);
            entity.Property(e => e.TerminalClass).HasMaxLength(50);
            entity.Property(e => e.TerminalCoorX).HasMaxLength(20);
            entity.Property(e => e.TerminalCoorY).HasMaxLength(20);
            entity.Property(e => e.TerminalIndependency).HasMaxLength(50);
            entity.Property(e => e.TerminalPinPad).HasMaxLength(50);
            entity.Property(e => e.TerminalPosStand).HasMaxLength(50);

            entity.HasOne(d => d.Terminal).WithOne(p => p.TerminalRetailerInformation)
                .HasForeignKey<TerminalRetailerInformation>(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalRetailerInformation_Terminals");
        });

        modelBuilder.Entity<TerminalSIM_History>(entity =>
        {
            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.New_SIM_SN).HasMaxLength(50);
            entity.Property(e => e.Old_SIM_SN).HasMaxLength(50);
        });

        modelBuilder.Entity<TerminalTypeHistories>(entity =>
        {
            entity.HasKey(e => e.TerminalTypeHistoryId);

            entity.Property(e => e.TerminalTypeHistoryCreateDate).HasMaxLength(20);

            entity.HasOne(d => d.TerminalType).WithMany(p => p.TerminalTypeHistories)
                .HasForeignKey(d => d.TerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalTypeHistories_TerminalTypes");
        });

        modelBuilder.Entity<TerminalTypeSoftwareVersion>(entity =>
        {
            entity.HasOne(d => d.SoftwareVersion).WithMany(p => p.TerminalTypeSoftwareVersion)
                .HasForeignKey(d => d.SoftwareVersionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalTypeSoftwareVersion_SoftwareVersions");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.TerminalTypeSoftwareVersion)
                .HasForeignKey(d => d.TerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalTypeSoftwareVersion_TerminalTypes");
        });

        modelBuilder.Entity<TerminalTypes>(entity =>
        {
            entity.HasKey(e => e.TerminalTypeId);

            entity.Property(e => e.Hidden).HasDefaultValue(false);
            entity.Property(e => e.TerminalTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<TerminalVerificationData>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.TRSN).HasMaxLength(10);
        });

        modelBuilder.Entity<Terminals>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.HasIndex(e => new { e.TerminalIsActive, e.TerminalStatus }, "<Name of Missing Index, sysname,>");

            entity.HasIndex(e => e.BankId, "<terBank, sysname,>");

            entity.HasIndex(e => e.TRSN, "AK_Terminal_TRSN")
                .IsUnique()
                .HasFilter("([TRSN] IS NOT NULL)");

            entity.HasIndex(e => e.TerminalSerialNo, "AK_Terminals_SN")
                .IsUnique()
                .HasFilter("([TerminalSerialNo]<>'' AND [TerminalSerialNo] IS NOT NULL)");

            entity.HasIndex(e => new { e.RetailerId, e.TerminalStatus }, "test1");

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.ActualTMSUpdateTime).HasMaxLength(50);
            entity.Property(e => e.AllowOpenPaperTicket).HasDefaultValue(true);
            entity.Property(e => e.IntegrationType).HasMaxLength(50);
            entity.Property(e => e.OtpCode).HasMaxLength(50);
            entity.Property(e => e.ReconciliationDate).HasMaxLength(20);
            entity.Property(e => e.ReconciliationTime).HasMaxLength(20);
            entity.Property(e => e.SIMId).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.SimProviderId_deleted).HasColumnName("SimProviderId-deleted");
            entity.Property(e => e.TMSschedule).HasMaxLength(50);
            entity.Property(e => e.TRSN).HasMaxLength(10);
            entity.Property(e => e.TerminalCreateDate).HasMaxLength(50);
            entity.Property(e => e.TerminalExpDate).HasMaxLength(20);
            entity.Property(e => e.TerminalGateway).HasMaxLength(20);
            entity.Property(e => e.TerminalIPAddress).HasMaxLength(20);
            entity.Property(e => e.TerminalInstallationDate).HasMaxLength(20);
            entity.Property(e => e.TerminalSerialNo).HasMaxLength(50);
            entity.Property(e => e.TerminalStatus)
                .HasMaxLength(50)
                .HasDefaultValue("New");
            entity.Property(e => e.Transaction_isPurchase).HasDefaultValue(true);

            entity.HasOne(d => d.Bank).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_Banks");

            entity.HasOne(d => d.BankTMSReference).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.BankTMSReferenceId)
                .HasConstraintName("FK_Terminals_BankTMSReference");

            entity.HasOne(d => d.ConnectionType).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.ConnectionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_ConnectionTypes");

            entity.HasOne(d => d.NetworkProvider).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.NetworkProviderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_NetworkProviders");

            entity.HasOne(d => d.OwnerShip).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.OwnerShipId)
                .HasConstraintName("FK_Terminals_TerminalOwnerShip");

            entity.HasOne(d => d.Retailer).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_Retailers");

            entity.HasOne(d => d.SIM).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.SIMId)
                .HasConstraintName("FK_Terminals_SIMs");

            entity.HasOne(d => d.SPAN).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.SPANId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_SPANs");

            entity.HasOne(d => d.SoftwareVersion).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.SoftwareVersionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_SoftwareVersions");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.TerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminals_TerminalTypes");
        });

        modelBuilder.Entity<TerminalsBase>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.OTP).HasMaxLength(50);
            entity.Property(e => e.TRSN).HasMaxLength(10);
        });

        modelBuilder.Entity<TerminalsCompanies>(entity =>
        {
            entity.HasKey(e => e.TerminalId).HasName("PK_TerminalContractCompanies");

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.TerminalCompanyName).HasMaxLength(50);
        });

        modelBuilder.Entity<TerminalsImages>(entity =>
        {
            entity.HasKey(e => e.ImageId)
                .HasName("PK_TerminalsImages_1")
                .IsClustered(false);

            entity.HasIndex(e => new { e.TerminalId, e.IsValid }, "<Name of Missing Index, sysname,>");

            entity.HasIndex(e => new { e.ImageId, e.TerminalId, e.IsValid, e.CreateDateTime, e.CreatedBy, e.Expired }, "ClusteredIndex-20211104-131321").IsClustered();

            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.ImageFilePath).HasMaxLength(500);

            entity.HasOne(d => d.Terminal).WithMany(p => p.TerminalsImages)
                .HasForeignKey(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsImages_Terminals");
        });

        modelBuilder.Entity<TerminalsPaperQuantity>(entity =>
        {
            entity.Property(e => e.Retailer_Telephone).HasMaxLength(50);

            entity.HasOne(d => d.Terminal).WithMany(p => p.TerminalsPaperQuantity)
                .HasForeignKey(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsPaperQuantity_Terminals");
        });

        modelBuilder.Entity<TerminalsRange>(entity =>
        {
            entity.HasKey(e => e.RangeId);

            entity.Property(e => e.RangeId).ValueGeneratedNever();
            entity.Property(e => e.Remarks).HasMaxLength(250);
        });

        modelBuilder.Entity<TerminalsUpdateHistory>(entity =>
        {
            entity.Property(e => e.TerminalUpdateHistoryIntegrationType).HasMaxLength(50);
            entity.Property(e => e.TerminalUpdateHistoryReconciliationDate).HasMaxLength(20);
            entity.Property(e => e.TerminalUpdateHistoryReconciliationTime).HasMaxLength(20);
            entity.Property(e => e.TerminalUpdateHistoryTRSM).HasMaxLength(50);
            entity.Property(e => e.TerminalsUpdateHistoryCreateDateTime).HasMaxLength(50);
            entity.Property(e => e.TerminalsUpdateHistoryExpDate).HasMaxLength(20);
            entity.Property(e => e.TerminalsUpdateHistoryGateway).HasMaxLength(20);
            entity.Property(e => e.TerminalsUpdateHistoryIPAddress).HasMaxLength(20);
            entity.Property(e => e.TerminalsUpdateHistoryInstallationDate).HasMaxLength(20);
            entity.Property(e => e.TerminalsUpdateHistorySerialNo).HasMaxLength(50);
            entity.Property(e => e.TerminalsUpdateHistoryStatus)
                .HasMaxLength(50)
                .HasDefaultValue("New");
            entity.Property(e => e.TerminalsUpdateHistoryTerminalCreateDate).HasMaxLength(20);

            entity.HasOne(d => d.TerminalsUpdateHistoryBank).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryBankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_Banks");

            entity.HasOne(d => d.TerminalsUpdateHistoryConnectionType).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryConnectionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_ConnectionTypes");

            entity.HasOne(d => d.TerminalsUpdateHistoryCreatedByNavigation).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryCreatedBy)
                .HasConstraintName("FK_TerminalsUpdateHistory_Users");

            entity.HasOne(d => d.TerminalsUpdateHistoryNetworkProvider).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryNetworkProviderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_NetworkProviders");

            entity.HasOne(d => d.TerminalsUpdateHistoryRetailer).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryRetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_Retailers");

            entity.HasOne(d => d.TerminalsUpdateHistorySPAN).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistorySPANId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_SPANs");

            entity.HasOne(d => d.TerminalsUpdateHistorySoftwareVersion).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistorySoftwareVersionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_SoftwareVersions");

            entity.HasOne(d => d.TerminalsUpdateHistoryTerminalType).WithMany(p => p.TerminalsUpdateHistory)
                .HasForeignKey(d => d.TerminalsUpdateHistoryTerminalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalsUpdateHistory_TerminalTypes");
        });

        modelBuilder.Entity<TicketJobOrderDrafts>(entity =>
        {
            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.ClientMobile).HasMaxLength(50);
            entity.Property(e => e.Date).HasMaxLength(50);
            entity.Property(e => e.RequestType).HasMaxLength(50);
            entity.Property(e => e.RetailerName).HasMaxLength(150);
            entity.Property(e => e.ServiceLevel).HasMaxLength(50);
            entity.Property(e => e.SimSN).HasMaxLength(50);
            entity.Property(e => e.TelephoneNo).HasMaxLength(50);
            entity.Property(e => e.TerminalSerialNo).HasMaxLength(50);
            entity.Property(e => e.Time).HasMaxLength(50);

            entity.HasOne(d => d.City).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK_TicketJobOrderDrafts_MainCities");

            entity.HasOne(d => d.ConnectionType).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.ConnectionTypeId)
                .HasConstraintName("FK_TicketJobOrderDrafts_ConnectionTypes");

            entity.HasOne(d => d.NetworkProvider).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.NetworkProviderId)
                .HasConstraintName("FK_TicketJobOrderDrafts_NetworkProviders");

            entity.HasOne(d => d.SimProvider).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.SimProviderId)
                .HasConstraintName("FK_TicketJobOrderDrafts_SIMProviders");

            entity.HasOne(d => d.SoftwareVersion).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.SoftwareVersionId)
                .HasConstraintName("FK_TicketJobOrderDrafts_SoftwareVersions");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.TerminalTypeId)
                .HasConstraintName("FK_TicketJobOrderDrafts_TerminalTypes");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketJobOrderDrafts_Ticktes");

            entity.HasOne(d => d.TicketType).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.TicketTypeId)
                .HasConstraintName("FK_TicketJobOrderDrafts_TicketTypes");

            entity.HasOne(d => d.user).WithMany(p => p.TicketJobOrderDrafts)
                .HasForeignKey(d => d.userId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketJobOrderDrafts_Users");
        });

        modelBuilder.Entity<TicketJobOrders>(entity =>
        {
            entity.HasKey(e => e.TicketJobOrderId).IsClustered(false);

            entity.HasIndex(e => e.IsQualityChecked, "<Name of Missing Index, sysname,>");

            entity.HasIndex(e => e.IsQualityChecked, "<Name of Missing Index1, sysname,>");

            entity.HasIndex(e => new { e.TicketId, e.IsQualityChecked }, "<Name2 of Missing Index, sysname,>");

            entity.HasIndex(e => new { e.TicketJobOrderId, e.TicketId, e.TicketJobOrderCreatedById, e.TicketJobOrderCreatedDate, e.TicketJobOrderIsCompleted, e.IsQualityChecked, e.IsRejected, e.JobOrderCheckedBy, e.IsPickedByJO }, "ClusteredIndex-20211104-131627").IsClustered();

            entity.HasIndex(e => new { e.TicketJobOrderId, e.TicketId, e.TicketJobOrderCreatedById, e.TicketJobOrderCreatedDate, e.TicketJobOrderIsCompleted, e.IsQualityChecked, e.IsRejected, e.JobOrderCheckedBy, e.IsPickedByJO }, "NonClusteredIndex-20211005-133703");

            entity.Property(e => e.TicketJobOrderCreatedDate).HasMaxLength(20);
            entity.Property(e => e.TicketJobOrderIsCompleted).HasDefaultValue(false);

            entity.HasOne(d => d.JobOrderCheckedByNavigation).WithMany(p => p.TicketJobOrders)
                .HasForeignKey(d => d.JobOrderCheckedBy)
                .HasConstraintName("FK_TicketJobOrders_Users");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketJobOrders)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketJobOrders_Ticktes");
        });

        modelBuilder.Entity<TicketResponseEmails>(entity =>
        {
            entity.HasKey(e => e.TicketResponseEmailId);

            entity.Property(e => e.TicketResponseEmailBankRequestNo).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketResponses>(entity =>
        {
            entity.HasKey(e => e.TicketResponseId)
                .HasName("PK_TicketResponseId")
                .IsClustered(false);

            entity.HasIndex(e => new { e.ResponseId, e.iTicketResponseCreateDate }, "<Index, sysname,>");

            entity.HasIndex(e => new { e.TechnicianId, e.iTicketResponseCreateDate }, "<Index2, sysname,>");

            entity.HasIndex(e => e.TechnicianId, "<Name of Missing Index, sysname,>");

            entity.HasIndex(e => e.TicketId, "<res, sysname,>");

            entity.HasIndex(e => e.TicketResponseId, "IX_TicketResponseId").IsClustered();

            entity.Property(e => e.TicketResponseClientName).HasMaxLength(50);
            entity.Property(e => e.TicketResponseCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketResponseIsDeleted).HasDefaultValue(false);
            entity.Property(e => e.TicketResponsePaperQty).HasMaxLength(50);
            entity.Property(e => e.TicketResponseScheduleDate).HasMaxLength(20);

            entity.HasOne(d => d.IntegrationType).WithMany(p => p.TicketResponses)
                .HasForeignKey(d => d.IntegrationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketResponses_IntegrationType");

            entity.HasOne(d => d.Response).WithMany(p => p.TicketResponses)
                .HasForeignKey(d => d.ResponseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketResponses_Responses");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketResponses)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketResponses_Ticktes");
        });

        modelBuilder.Entity<TicketResponsesLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId);

            entity.Property(e => e.CreateDateTime).HasMaxLength(50);
            entity.Property(e => e.Latitude).HasMaxLength(50);
            entity.Property(e => e.Longitude).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketResponsesLocation)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK_TicketResponsesLocation_Ticktes");

            entity.HasOne(d => d.TicketResponse).WithMany(p => p.TicketResponsesLocation)
                .HasForeignKey(d => d.TicketResponseId)
                .HasConstraintName("FK_TicketResponsesLocation_TicketResponses");
        });

        modelBuilder.Entity<TicketSMSSends>(entity =>
        {
            entity.HasKey(e => e.TicketSMSSendId).HasName("PK_TicketSMSSend");

            entity.Property(e => e.NoAnswerFlag).HasDefaultValue(false);
            entity.Property(e => e.TicketNotificationIsSent).HasDefaultValue(false);
            entity.Property(e => e.TicketSMSSendCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketSMSSendIsSent).HasDefaultValue(false);
            entity.Property(e => e.TicketSMSSendTerminalClass).HasMaxLength(50);

            entity.HasOne(d => d.Technician).WithMany(p => p.TicketSMSSends)
                .HasForeignKey(d => d.TechnicianId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketSMSSends_Users");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketSMSSends)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketSMSSends_Ticktes");
        });

        modelBuilder.Entity<TicketSpareParts>(entity =>
        {
            entity.HasKey(e => e.TicketSparePartId);

            entity.Property(e => e.TicketSparePartApprovedBy).HasMaxLength(50);
            entity.Property(e => e.TicketSparePartApprovedDate).HasMaxLength(20);
            entity.Property(e => e.TicketSparePartApprovedRemarks).HasMaxLength(50);
            entity.Property(e => e.TicketSparePartCreateDate).HasMaxLength(30);

            entity.HasOne(d => d.SparePart).WithMany(p => p.TicketSpareParts)
                .HasForeignKey(d => d.SparePartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketSpareParts_SpareParts");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketSpareParts)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketSpareParts_Ticktes");
        });

        modelBuilder.Entity<TicketStatuses>(entity =>
        {
            entity.HasKey(e => e.TicketStatusId);

            entity.Property(e => e.TicketStatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketTypeResponses>(entity =>
        {
            entity.HasOne(d => d.Response).WithMany(p => p.TicketTypeResponses)
                .HasForeignKey(d => d.ResponseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketTypeResponses_Responses");

            entity.HasOne(d => d.TicketType).WithMany(p => p.TicketTypeResponses)
                .HasForeignKey(d => d.TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketTypeResponses_TicketTypes");
        });

        modelBuilder.Entity<TicketTypes>(entity =>
        {
            entity.HasKey(e => e.TicketTypeId);

            entity.Property(e => e.MainTicketTypeName).HasMaxLength(50);
            entity.Property(e => e.ShowInSLA).HasDefaultValue(false);
            entity.Property(e => e.TicketTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketWrongNumberSMS>(entity =>
        {
            entity.Property(e => e.sendDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketsCallBack>(entity =>
        {
            entity.HasKey(e => e.TicketCallBackId);

            entity.HasIndex(e => e.TicketId, "<Name of Missing Index, sysname,>");

            entity.Property(e => e.CUSTOMER_SATISFACTION).HasMaxLength(150);
            entity.Property(e => e.NOT_SATISFIED_CUSTOMER_REASON).HasMaxLength(250);
            entity.Property(e => e.TicketCallBackClientName).HasMaxLength(50);
            entity.Property(e => e.TicketCallBackClientTelephone).HasMaxLength(50);
            entity.Property(e => e.TicketCallBackCreateDate).HasMaxLength(20);

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketsCallBack)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketsCallBack_Ticktes");
        });

        modelBuilder.Entity<TicketsLocation>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Latitude).HasMaxLength(50);
            entity.Property(e => e.Longitude).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketsLocation)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketsLocation_Ticktes");
        });

        modelBuilder.Entity<Ticktes>(entity =>
        {
            entity.HasKey(e => e.TicketId);

            entity.HasIndex(e => e.TicketStatusId, "<Index3, sysname,>");

            entity.HasIndex(e => new { e.TicketTypeId, e.TicketStatusId }, "<Index4, sysname,>");

            entity.HasIndex(e => new { e.TerminalId, e.TicketTypeId }, "<Name of Missing Index, sysname,>");

            entity.HasIndex(e => e.TicketLastResponseId, "<Name of Missing Index1, sysname,>");

            entity.HasIndex(e => e.TicketStatusId, "<index, sysname,>");

            entity.HasIndex(e => new { e.TicketStatusId, e.TicketShowInSLA }, "<tecketIndex, sysname,>");

            entity.HasIndex(e => e.TicketStatusId, "<tic, sysname,>");

            entity.HasIndex(e => e.TicketStatusId, "<ticktss, sysname,>");

            entity.HasIndex(e => new { e.TicketTypeId, e.TicketStatusId }, "<tickttype, sysname,>");

            entity.HasIndex(e => e.TicketStatusId, "<tikss, sysname,>");

            entity.HasIndex(e => new { e.RetailerId, e.TicketStatusId, e.TicketTypeId }, "test2");

            entity.Property(e => e.ClosedBy).HasMaxLength(50);
            entity.Property(e => e.TicketAssignDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketBankRequestNo).HasMaxLength(50);
            entity.Property(e => e.TicketContactBy).HasMaxLength(50);
            entity.Property(e => e.TicketContactExtraTelephone).HasMaxLength(50);
            entity.Property(e => e.TicketContactName)
                .HasMaxLength(50)
                .HasDefaultValue("BY SYSTEM");
            entity.Property(e => e.TicketContactTelephone).HasMaxLength(50);
            entity.Property(e => e.TicketCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketPriority).HasMaxLength(50);
            entity.Property(e => e.TicketShowInSLA).HasDefaultValue(true);
            entity.Property(e => e.UnderFLM).HasDefaultValue(false);
            entity.Property(e => e.isSendToFSS).HasDefaultValue(false);
            entity.Property(e => e.oldTicketCreateDateTime).HasMaxLength(30);

            entity.HasOne(d => d.Retailer).WithMany(p => p.Ticktes)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticktes_Retailers");

            entity.HasOne(d => d.Terminal).WithMany(p => p.Ticktes)
                .HasForeignKey(d => d.TerminalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticktes_Terminals");

            entity.HasOne(d => d.TicketStatus).WithMany(p => p.Ticktes)
                .HasForeignKey(d => d.TicketStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticktes_TicketStatuses");

            entity.HasOne(d => d.TicketType).WithMany(p => p.Ticktes)
                .HasForeignKey(d => d.TicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticktes_TicketTypes");
        });

        modelBuilder.Entity<UserGroups>(entity =>
        {
            entity.HasKey(e => e.UserGroupId);

            entity.Property(e => e.UserGroupName).HasMaxLength(50);
        });

        modelBuilder.Entity<UserInventoryPermissions>(entity =>
        {
            entity.HasOne(d => d.User).WithMany(p => p.UserInventoryPermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserInventoryPermissions_Users");
        });

        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.HasIndex(e => e.UserMobile, "UserMobile")
                .IsUnique()
                .HasFilter("([UserMobile] IS NOT NULL)");

            entity.Property(e => e.AllowSupportByPhoneRes).HasDefaultValue(true);
            entity.Property(e => e.DeviceName).HasMaxLength(50);
            entity.Property(e => e.TechnicianTotalDailyTickets).HasDefaultValue(0);
            entity.Property(e => e.TransferTickets).HasDefaultValue(false);
            entity.Property(e => e.UserEmail).HasMaxLength(50);
            entity.Property(e => e.UserExpiryDate).HasMaxLength(20);
            entity.Property(e => e.UserMobile).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);
            entity.Property(e => e.UserPassword).HasMaxLength(50);

            entity.HasOne(d => d.UserGroup).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_UserGroups");

            entity.HasMany(d => d.Permission).WithMany(p => p.User)
                .UsingEntity<Dictionary<string, object>>(
                    "UserPermissions",
                    r => r.HasOne<Permissions>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserPermissions_Permissions"),
                    l => l.HasOne<Users>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserPermissions_Users"),
                    j =>
                    {
                        j.HasKey("UserId", "PermissionId");
                    });
        });

        modelBuilder.Entity<UsersToken>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId).ValueGeneratedNever();
        });

        modelBuilder.Entity<WasslArea>(entity =>
        {
            entity.Property(e => e.WasslAreaCode).HasMaxLength(50);
            entity.Property(e => e.WasslAreaName).HasMaxLength(50);
        });

        modelBuilder.Entity<WasslTickets>(entity =>
        {
            entity.HasIndex(e => e.TicketId, "TicketId");

            entity.Property(e => e.FullAddress).HasMaxLength(250);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.WasslAreaName).HasMaxLength(50);
            entity.Property(e => e.isSend).HasDefaultValue(false);

            entity.HasOne(d => d.Ticket).WithMany(p => p.WasslTickets)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WasslTickets_Ticktes");
        });

        modelBuilder.Entity<XTMSTerminal>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
        });

        modelBuilder.Entity<jj>(entity =>
        {
            entity.HasKey(e => e.Terminal_Id);

            entity.Property(e => e.R).HasMaxLength(50);
            entity.Property(e => e.Tid).HasMaxLength(550);
            entity.Property(e => e.Value1).HasMaxLength(50);
            entity.Property(e => e.Value2).HasMaxLength(150);
            entity.Property(e => e.Value3).HasMaxLength(150);
            entity.Property(e => e.Value4).HasMaxLength(150);
            entity.Property(e => e.Value5).HasMaxLength(150);
        });

        modelBuilder.Entity<onBoardingAttempt>(entity =>
        {
            entity.Property(e => e.AttemptTime).HasMaxLength(50);
            entity.Property(e => e.ContactBy).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(150);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.onBoardingAttempt)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_onBoardingAttempt_Users");
        });

        modelBuilder.Entity<trmInvTemp>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.InvoiceNo).HasMaxLength(50);
            entity.Property(e => e.PONo)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<vSLA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vSLA");

            entity.Property(e => e.BankName).HasMaxLength(50);
            entity.Property(e => e.MainAreaName).HasMaxLength(50);
            entity.Property(e => e.MainCityName).HasMaxLength(50);
            entity.Property(e => e.ResponseName).HasMaxLength(150);
            entity.Property(e => e.RetailerName).HasMaxLength(150);
            entity.Property(e => e.TerminalClass).HasMaxLength(50);
            entity.Property(e => e.TicketCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketResponseCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<vTIS>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vTIS");

            entity.Property(e => e.ResponseName).HasMaxLength(150);
            entity.Property(e => e.RetailerName).HasMaxLength(150);
            entity.Property(e => e.TicketCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketResponseCreateDateTime).HasMaxLength(30);
            entity.Property(e => e.TicketStatusName).HasMaxLength(50);
            entity.Property(e => e.TicketTypeName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
