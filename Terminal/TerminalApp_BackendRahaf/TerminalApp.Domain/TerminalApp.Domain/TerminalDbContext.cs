using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Domain.TerminalApp.Domain;

public partial class TerminalDbContext : DbContext
{

    public TerminalDbContext(DbContextOptions<TerminalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Audit> Audits { get; set; }

    public virtual DbSet<AuditInformation> AuditInformations { get; set; }

    public virtual DbSet<AuditXml> AuditXmls { get; set; }

    public virtual DbSet<AuditXmltest> AuditXmltests { get; set; }

    public virtual DbSet<AutoGenerateReceipt> AutoGenerateReceipts { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BankAccount> BankAccounts { get; set; }

    public virtual DbSet<BankSettlement> BankSettlements { get; set; }

    public virtual DbSet<BankSettlementDetail> BankSettlementDetails { get; set; }

    public virtual DbSet<BankSettlementRequest> BankSettlementRequests { get; set; }

    public virtual DbSet<BankTemplate> BankTemplates { get; set; }

    public virtual DbSet<BankUserLevel> BankUserLevels { get; set; }

    public virtual DbSet<CompareBranch> CompareBranches { get; set; }

    public virtual DbSet<DeleteDuplicate> DeleteDuplicates { get; set; }

    public virtual DbSet<HostResponseCode> HostResponseCodes { get; set; }

    public virtual DbSet<IntegrationRequest> IntegrationRequests { get; set; }

    public virtual DbSet<IntegrationTransaction> IntegrationTransactions { get; set; }

    public virtual DbSet<Level> Levels { get; set; }

    public virtual DbSet<LoaderStatus> LoaderStatuses { get; set; }

    public virtual DbSet<Lookup> Lookups { get; set; }

    public virtual DbSet<MPosholder> MPosholders { get; set; }

    public virtual DbSet<MPosuser> MPosusers { get; set; }

    public virtual DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }

    public virtual DbSet<MissedReconciliationTransaction> MissedReconciliationTransactions { get; set; }

    public virtual DbSet<MonitoringDashboard> MonitoringDashboards { get; set; }

    public virtual DbSet<MonthlyAmount> MonthlyAmounts { get; set; }

    public virtual DbSet<Notice> Notices { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OriginalReconciliationDatum> OriginalReconciliationData { get; set; }

    public virtual DbSet<ReconcilationNotCompleted> ReconcilationNotCompleteds { get; set; }

    public virtual DbSet<Reconciliation> Reconciliations { get; set; }

    public virtual DbSet<ReconciliationXmlBasicDetail> ReconciliationXmlBasicDetails { get; set; }

    public virtual DbSet<ReconciliationXmlOtherDetail> ReconciliationXmlOtherDetails { get; set; }

    public virtual DbSet<ReportRequest> ReportRequests { get; set; }

    public virtual DbSet<ReportRequestDetail> ReportRequestDetails { get; set; }

    public virtual DbSet<ReportRequestTerminal> ReportRequestTerminals { get; set; }

    public virtual DbSet<Retailer> Retailers { get; set; }

    public virtual DbSet<ShortLink> ShortLinks { get; set; }

    public virtual DbSet<SpecialUser> SpecialUsers { get; set; }

    public virtual DbSet<Table1> Table1s { get; set; }

    public virtual DbSet<TempOriginalXml> TempOriginalXmls { get; set; }

    public virtual DbSet<TempOriginalXml2> TempOriginalXml2s { get; set; }

    public virtual DbSet<TempOriginalXmldefault> TempOriginalXmldefaults { get; set; }

    public virtual DbSet<TempOriginalXmldefaultMobily> TempOriginalXmldefaultMobilies { get; set; }

    public virtual DbSet<Terminal> Terminals { get; set; }

    public virtual DbSet<TerminalDetail> TerminalDetails { get; set; }

    public virtual DbSet<TicketStatus> TicketStatuses { get; set; }

    public virtual DbSet<TotalPayment> TotalPayments { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TransactionNew> TransactionNews { get; set; }

    public virtual DbSet<TransactionsBonat> TransactionsBonats { get; set; }

    public virtual DbSet<TransactionsEMcRey> TransactionsEMcReys { get; set; }

    public virtual DbSet<TransactionsFoodic> TransactionsFoodics { get; set; }

    public virtual DbSet<TransactionsXmlDetail> TransactionsXmlDetails { get; set; }

    public virtual DbSet<TransactionsXmlStcpay> TransactionsXmlStcpays { get; set; }

    public virtual DbSet<UnProcessedXml> UnProcessedXmls { get; set; }

    public virtual DbSet<UpdateReconId> UpdateReconIds { get; set; }

    public virtual DbSet<UpdateTransactionStatusPrevious2Month> UpdateTransactionStatusPrevious2Months { get; set; }

    public virtual DbSet<UpdateTransactionStatusPrevious3Month> UpdateTransactionStatusPrevious3Months { get; set; }

    public virtual DbSet<UpdateTransactionStatusPreviousMonth> UpdateTransactionStatusPreviousMonths { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserGroup> UserGroups { get; set; }

    public virtual DbSet<UserPrivilege> UserPrivileges { get; set; }

    public virtual DbSet<ValidateTerminal> ValidateTerminals { get; set; }

    public virtual DbSet<VerifyCode> VerifyCodes { get; set; }
    public virtual DbSet<UserLevel> UserLevels { get; set; }    

 

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=83.101.151.154;Database=TIS;MultipleActiveResultSets=true;Password=P@$$w0rd@SQL;User ID=sa;Encrypt=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_CS_AS");

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.UserId, "IX_AspNetUsers_UserId");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUsers).HasForeignKey(d => d.UserId);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Audit>(entity =>
        {
            entity.ToTable("Audit");

            entity.HasOne(d => d.Retailer).WithMany(p => p.Audits)
                .HasForeignKey(d => d.RetailerId)
                .HasConstraintName("FK_Audit_Retailer");
        });

        modelBuilder.Entity<AuditXml>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AuditXML");

            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.Rnn)
                .HasMaxLength(50)
                .HasColumnName("RNN");
        });


        modelBuilder.Entity<AuditXmltest>(entity =>
        {
            entity.ToTable("AuditXMLTest");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AmountTest).HasMaxLength(50);
            entity.Property(e => e.RnnTest).HasMaxLength(50);
        });

        modelBuilder.Entity<AutoGenerateReceipt>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AutoGenerateReceipt");

            entity.Property(e => e.IsRead).HasColumnName("isRead");
            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.ToTable("Bank");

            entity.Property(e => e.BankId).ValueGeneratedNever();
            entity.Property(e => e.BankName).HasMaxLength(50);
        });

        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.Property(e => e.AmericanExpressCommission).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.BankId).HasColumnName("Bank_Id");
            entity.Property(e => e.LevelId).HasColumnName("Level_Id");
            entity.Property(e => e.MadaCommission).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MasterCommission).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Vat)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("VAT");
            entity.Property(e => e.VisaCommission).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.Bank).WithMany(p => p.BankAccounts)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankAccounts_Bank");

            entity.HasOne(d => d.Retailer).WithMany(p => p.BankAccounts)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankAccounts_Retialer");
        });

        modelBuilder.Entity<BankSettlement>(entity =>
        {
            entity.ToTable("BankSettlement");

            entity.Property(e => e.Date).HasMaxLength(50);
            entity.Property(e => e.IDate).HasColumnName("iDate");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.UserId).HasColumnName("User_Id");
        });

        modelBuilder.Entity<BankSettlementDetail>(entity =>
        {
            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.ApprovalCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("((-1))");
            entity.Property(e => e.Rnn)
                .HasMaxLength(50)
                .HasColumnName("RNN");

            entity.HasOne(d => d.BankSettlement).WithMany(p => p.BankSettlementDetails)
                .HasForeignKey(d => d.BankSettlementId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankSettlementDetails_BankSettlementRequest");
        });

        modelBuilder.Entity<BankSettlementRequest>(entity =>
        {
            entity.HasKey(e => e.BankSettlementId);

            entity.ToTable("BankSettlementRequest");

            entity.Property(e => e.BankSettlementId).ValueGeneratedNever();
            entity.Property(e => e.CompareStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
            entity.Property(e => e.CompletedDateTime).HasMaxLength(50);
            entity.Property(e => e.ICompletedDateTime).HasColumnName("iCompletedDateTime");
            entity.Property(e => e.IRequestDateTime).HasColumnName("iRequestDateTime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.RequestDateTime).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
        });

        modelBuilder.Entity<BankTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BankTemplate_1");

            entity.ToTable("BankTemplate");

            entity.Property(e => e.BankId).HasColumnName("Bank_Id");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");

            entity.HasOne(d => d.Bank).WithMany(p => p.BankTemplates)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankTemplate_Lookup");

            entity.HasOne(d => d.Retailer).WithMany(p => p.BankTemplates)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankTemplate_Retailer");
        });

        modelBuilder.Entity<BankUserLevel>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LevelId });

            entity.ToTable("BankUserLevel");

            entity.HasOne(d => d.Level).WithMany(p => p.BankUserLevels)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankUserLevel_Level");

            entity.HasOne(d => d.User).WithMany(p => p.BankUserLevels)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_BankUserLevel_Users");
        });

        modelBuilder.Entity<CompareBranch>(entity =>
        {
            entity.HasKey(e => e.TerminalId);

            entity.ToTable("CompareBranch");

            entity.Property(e => e.TerminalId).ValueGeneratedNever();
            entity.Property(e => e.BranchCode).HasMaxLength(50);
        });

        modelBuilder.Entity<DeleteDuplicate>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DeleteDuplicate");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<HostResponseCode>(entity =>
        {
            entity.ToTable("HostResponseCode");

            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.ResponseCode).HasMaxLength(50);
            entity.Property(e => e.ResponseMessageEnglish).HasMaxLength(250);
        });

        modelBuilder.Entity<IntegrationRequest>(entity =>
        {
            entity.ToTable("IntegrationRequest");

            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.CancelDateTime).HasMaxLength(50);
            entity.Property(e => e.ExpiredDateTime).HasMaxLength(50);
            entity.Property(e => e.ICancelDateTime).HasColumnName("iCancelDateTime");
            entity.Property(e => e.IExpiredDateTime).HasColumnName("iExpiredDateTime");
            entity.Property(e => e.IInsertDateTime).HasColumnName("iInsertDateTime");
            entity.Property(e => e.InsertDateTime).HasMaxLength(50);
            entity.Property(e => e.IsCanceled)
                .HasDefaultValue(false)
                .HasColumnName("isCanceled");
            entity.Property(e => e.IsExpired)
                .HasDefaultValue(false)
                .HasColumnName("isExpired");
            entity.Property(e => e.OrderId).HasMaxLength(50);
            entity.Property(e => e.Rrn)
                .HasMaxLength(50)
                .HasColumnName("RRN");
            entity.Property(e => e.Sn)
                .HasMaxLength(50)
                .HasColumnName("SN");
            entity.Property(e => e.Tid)
                .HasMaxLength(50)
                .HasColumnName("TID");
        });

        modelBuilder.Entity<IntegrationTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("IntegrationTransaction");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
            entity.Property(e => e.ActionCode).HasMaxLength(50);
            entity.Property(e => e.Aid)
                .HasMaxLength(50)
                .HasColumnName("AID");
            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.AuthCode).HasMaxLength(50);
            entity.Property(e => e.Bankid).HasMaxLength(50);
            entity.Property(e => e.CardExp).HasMaxLength(50);
            entity.Property(e => e.CardNum).HasMaxLength(50);
            entity.Property(e => e.CardScheme).HasMaxLength(50);
            entity.Property(e => e.CardSchemeId).HasMaxLength(50);
            entity.Property(e => e.CardType).HasMaxLength(50);
            entity.Property(e => e.MerchantId)
                .HasMaxLength(50)
                .HasColumnName("MerchantID");
            entity.Property(e => e.OrderId).HasMaxLength(50);
            entity.Property(e => e.Rrn)
                .HasMaxLength(50)
                .HasColumnName("RRN");
            entity.Property(e => e.Sn)
                .HasMaxLength(50)
                .HasColumnName("SN");
            entity.Property(e => e.Stan)
                .HasMaxLength(50)
                .HasColumnName("STAN");
            entity.Property(e => e.StatusCode).HasMaxLength(50);
            entity.Property(e => e.Tid)
                .HasMaxLength(50)
                .HasColumnName("TID");
            entity.Property(e => e.TransactionDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<Level>(entity =>
        {
            entity.ToTable("Level");

            entity.Property(e => e.EndTime).HasMaxLength(50);
            entity.Property(e => e.Lft).HasColumnName("lft");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.Rgt).HasColumnName("rgt");
            entity.Property(e => e.StartTime).HasMaxLength(50);


        });

        modelBuilder.Entity<LoaderStatus>(entity =>
        {
            entity.ToTable("LoaderStatus");

            entity.Property(e => e.AspUserId).HasMaxLength(50);
            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.Note).HasMaxLength(50);
            entity.Property(e => e.Percentage).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.StepName).HasMaxLength(50);
        });

        modelBuilder.Entity<Lookup>(entity =>
        {
            entity.ToTable("Lookup");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.LookupId).HasColumnName("Lookup_Id");
            entity.Property(e => e.LookupName)
                .HasMaxLength(50)
                .HasColumnName("Lookup_Name");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.TemplateAvailable).HasDefaultValue(false);
        });

        modelBuilder.Entity<MPosholder>(entity =>
        {
            entity.ToTable("mPOSHolders");

            entity.Property(e => e.BusinessUnit).HasMaxLength(250);
            entity.Property(e => e.CustomerName).HasMaxLength(250);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(50)
                .HasColumnName("IDNumber");
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
        });

        modelBuilder.Entity<MPosuser>(entity =>
        {
            entity.ToTable("mPOSUsers");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CommercialRegister).HasMaxLength(50);
            entity.Property(e => e.HashedPassword)
                .HasMaxLength(50)
                .HasColumnName("Hashed_Password");
            entity.Property(e => e.IdNumber)
                .HasMaxLength(50)
                .HasColumnName("ID_Number");
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.SerialNumber).HasMaxLength(50);
            entity.Property(e => e.Tid)
                .HasMaxLength(50)
                .HasColumnName("TID");
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.ToTable("MaintenanceRequest");

            entity.Property(e => e.ContactEmail).HasMaxLength(50);
            entity.Property(e => e.ContactName).HasMaxLength(50);
            entity.Property(e => e.ContactNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasMaxLength(50);
            entity.Property(e => e.ICreatedDate).HasColumnName("iCreatedDate");
            entity.Property(e => e.ILastResponseDate).HasColumnName("iLastResponseDate");
            entity.Property(e => e.IReminderDate).HasColumnName("iReminderDate");
            entity.Property(e => e.LastResponseDate).HasMaxLength(50);
            entity.Property(e => e.PaperQuantity).HasDefaultValue(0);
            entity.Property(e => e.ReminderDate).HasMaxLength(50);
            entity.Property(e => e.ReminderFlag).HasDefaultValue(false);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.TicketStatusId).HasDefaultValue(1);
            entity.Property(e => e.TicketTypeName).HasMaxLength(50);

            entity.HasOne(d => d.Level).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaintenanceRequest_Level");

            entity.HasOne(d => d.Retailer).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaintenanceRequest_Retailer");

            entity.HasOne(d => d.TicketStatus).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.TicketStatusId)
                .HasConstraintName("FK_MaintenanceRequest_TicketStatus");
        });

        modelBuilder.Entity<MissedReconciliationTransaction>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Aci)
                .HasMaxLength(50)
                .HasColumnName("ACI");
            entity.Property(e => e.AddressArb1).HasColumnName("address_arb_1");
            entity.Property(e => e.AddressArb2).HasColumnName("address_arb_2");
            entity.Property(e => e.AddressEng1).HasColumnName("address_eng_1");
            entity.Property(e => e.AddressEng2).HasColumnName("address_eng_2");
            entity.Property(e => e.Aid)
                .HasMaxLength(50)
                .HasColumnName("AID");
            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.Applbl)
                .HasMaxLength(50)
                .HasColumnName("APPLBL");
            entity.Property(e => e.Apvcd)
                .HasMaxLength(50)
                .HasColumnName("APVCD");
            entity.Property(e => e.BankId).HasMaxLength(50);
            entity.Property(e => e.Cash).HasMaxLength(50);
            entity.Property(e => e.ClaimCopy).HasMaxLength(50);
            entity.Property(e => e.Crypt)
                .HasMaxLength(50)
                .HasColumnName("CRYPT");
            entity.Property(e => e.Cvr)
                .HasMaxLength(50)
                .HasColumnName("CVR");
            entity.Property(e => e.DateTime).HasMaxLength(50);
            entity.Property(e => e.DownloadPhone)
                .HasMaxLength(50)
                .HasColumnName("download_phone");
            entity.Property(e => e.Em)
                .HasMaxLength(50)
                .HasColumnName("EM");
            entity.Property(e => e.Expdate)
                .HasMaxLength(50)
                .HasColumnName("EXPDATE");
            entity.Property(e => e.Fpan)
                .HasMaxLength(50)
                .HasColumnName("FPAN");
            entity.Property(e => e.InsertDateTime).HasMaxLength(50);
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.Kid)
                .HasMaxLength(50)
                .HasColumnName("KID");
            entity.Property(e => e.Mcc)
                .HasMaxLength(50)
                .HasColumnName("MCC");
            entity.Property(e => e.MerchantId)
                .HasMaxLength(50)
                .HasColumnName("MerchantID");
            entity.Property(e => e.Pan)
                .HasMaxLength(50)
                .HasColumnName("PAN");
            entity.Property(e => e.Par)
                .HasMaxLength(50)
                .HasColumnName("PAR");
            entity.Property(e => e.Pem)
                .HasMaxLength(50)
                .HasColumnName("PEM");
            entity.Property(e => e.PerEndDateTime).HasMaxLength(50);
            entity.Property(e => e.PerStartDateTime).HasMaxLength(50);
            entity.Property(e => e.ReconId).HasColumnName("Recon_Id");
            entity.Property(e => e.ResponseCode).HasMaxLength(50);
            entity.Property(e => e.Rrn)
                .HasMaxLength(50)
                .HasColumnName("RRN");
            entity.Property(e => e.Sales).HasMaxLength(50);
            entity.Property(e => e.Scid)
                .HasMaxLength(50)
                .HasColumnName("SCID");
            entity.Property(e => e.Stan)
                .HasMaxLength(50)
                .HasColumnName("STAN");
            entity.Property(e => e.TerminalId)
                .HasMaxLength(50)
                .HasColumnName("TerminalID");
            entity.Property(e => e.TerminalStatusCode).HasMaxLength(50);
            entity.Property(e => e.Tsi)
                .HasMaxLength(50)
                .HasColumnName("TSI");
            entity.Property(e => e.Tvr)
                .HasMaxLength(50)
                .HasColumnName("TVR");
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.Version).HasMaxLength(50);
        });

        modelBuilder.Entity<MonitoringDashboard>(entity =>
        {
            entity.ToTable("MonitoringDashboard");

            entity.Property(e => e.AspUserId).HasMaxLength(50);
            entity.Property(e => e.DelayedTime).HasMaxLength(50);
            entity.Property(e => e.HandeldReconciliationsUpdateDateTime).HasMaxLength(50);
            entity.Property(e => e.HandeldTransactionsUpdateDateTime).HasMaxLength(50);
            entity.Property(e => e.IHandeldReconciliationsUpdateDateTime).HasColumnName("iHandeldReconciliationsUpdateDateTime");
            entity.Property(e => e.IHandeldTransactionsUpdateDateTime).HasColumnName("iHandeldTransactionsUpdateDateTime");
            entity.Property(e => e.IReconciliationsUpdateDateTime).HasColumnName("iReconciliationsUpdateDateTime");
            entity.Property(e => e.ITerminalsUpdateDateTime).HasColumnName("iTerminalsUpdateDateTime");
            entity.Property(e => e.ITransactionsUpdateDateTime).HasColumnName("iTransactionsUpdateDateTime");
            entity.Property(e => e.InProgressVipreconciliations).HasColumnName("InProgressVIPReconciliations");
            entity.Property(e => e.LastProcessedTransactionDateTime).HasMaxLength(50);
            entity.Property(e => e.ReconciliationsUpdateDateTime).HasMaxLength(50);
            entity.Property(e => e.TerminalsUpdateDateTime).HasMaxLength(50);
            entity.Property(e => e.TransactionsUpdateDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<MonthlyAmount>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MonthlyAmount");

            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.MonthlyAmount1)
                .HasMaxLength(50)
                .HasColumnName("MonthlyAmount");
            entity.Property(e => e.SEndDateTime)
                .HasMaxLength(50)
                .HasColumnName("sEndDateTime");
            entity.Property(e => e.SStartDateTime)
                .HasMaxLength(50)
                .HasColumnName("sStartDateTime");
            entity.Property(e => e.UserId).HasColumnName("User_Id");
        });

        modelBuilder.Entity<Notice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NewFeaturesNotice");

            entity.ToTable("Notice");

            entity.Property(e => e.IsHide)
                .HasDefaultValue(false)
                .HasColumnName("isHide");
            entity.Property(e => e.MsgAr).HasMaxLength(250);
            entity.Property(e => e.MsgEng).HasMaxLength(250);
            entity.Property(e => e.PageName).HasMaxLength(50);
            entity.Property(e => e.TitleAr).HasMaxLength(50);
            entity.Property(e => e.TitleEng).HasMaxLength(50);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.Property(e => e.IDateTime).HasColumnName("iDateTime");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
        });

        modelBuilder.Entity<OriginalReconciliationDatum>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.ClaimCopy).HasMaxLength(50);
            entity.Property(e => e.DateTime).HasMaxLength(50);
            entity.Property(e => e.Flag)
                .HasDefaultValue(false)
                .HasColumnName("flag");
            entity.Property(e => e.ReconDate).HasMaxLength(50);
            entity.Property(e => e.ReconId)
                .HasMaxLength(50)
                .HasColumnName("Recon_Id");
            entity.Property(e => e.ReconiDate).HasMaxLength(50);
            entity.Property(e => e.ResponseCode).HasMaxLength(50);
            entity.Property(e => e.Rrn)
                .HasMaxLength(50)
                .HasColumnName("RRN");
            entity.Property(e => e.TerminalStatusCode).HasMaxLength(50);
            entity.Property(e => e.Tid).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<ReconcilationNotCompleted>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ReconcilationNotCompleted");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXML");
        });

        modelBuilder.Entity<Reconciliation>(entity =>
        {
            entity.HasKey(e => e.ReconId);

            entity.ToTable("Reconciliation");

            entity.Property(e => e.ReconId).HasColumnName("Recon_Id");
            entity.Property(e => e.BankId).HasMaxLength(50);
            entity.Property(e => e.EndDateTime).HasMaxLength(50);
            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.IsFailure)
                .HasDefaultValue(false)
                .HasColumnName("isFailure");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.IsReadNewVersion)
                .HasDefaultValue(false)
                .HasColumnName("isReadNewVersion");
            entity.Property(e => e.RetryCount).HasDefaultValue(0);
            entity.Property(e => e.SEndDateTime)
                .HasMaxLength(50)
                .HasColumnName("sEndDateTime");
            entity.Property(e => e.SStartDateTime)
                .HasMaxLength(50)
                .HasColumnName("sStartDateTime");
            entity.Property(e => e.StartDateTime).HasMaxLength(50);
        });

        modelBuilder.Entity<ReconciliationXmlBasicDetail>(entity =>
        {
            entity.Property(e => e.AddressArb1)
                .HasMaxLength(500)
                .HasColumnName("address_arb_1");
            entity.Property(e => e.AddressEng1)
                .HasMaxLength(500)
                .HasColumnName("address_eng_1");
            entity.Property(e => e.BankId).HasMaxLength(500);
            entity.Property(e => e.DownloadPhone)
                .HasMaxLength(500)
                .HasColumnName("download_phone");
            entity.Property(e => e.EndDateTime).HasMaxLength(500);
            entity.Property(e => e.Mcc)
                .HasMaxLength(500)
                .HasColumnName("MCC");
            entity.Property(e => e.MerchantId)
                .HasMaxLength(500)
                .HasColumnName("MerchantID");
            entity.Property(e => e.ReconcilationId).HasColumnName("Reconcilation_Id");
            entity.Property(e => e.RetailerNameArb).HasMaxLength(500);
            entity.Property(e => e.RetailerNameEng).HasMaxLength(500);
            entity.Property(e => e.Stan)
                .HasMaxLength(500)
                .HasColumnName("STAN");
            entity.Property(e => e.StartDateTime).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(500);
            entity.Property(e => e.Terminal16Id)
                .HasMaxLength(500)
                .HasColumnName("Terminal16ID");
            entity.Property(e => e.TerminalId)
                .HasMaxLength(500)
                .HasColumnName("TerminalID");
            entity.Property(e => e.TransactionTypeAr).HasMaxLength(500);
            entity.Property(e => e.TransactionTypeEn).HasMaxLength(500);
            entity.Property(e => e.Version).HasMaxLength(500);

            entity.HasOne(d => d.Reconcilation).WithMany(p => p.ReconciliationXmlBasicDetails)
                .HasForeignKey(d => d.ReconcilationId)
                .HasConstraintName("FK_ReconciliationXmlBasicDetails_Reconciliation");
        });

        modelBuilder.Entity<ReconciliationXmlOtherDetail>(entity =>
        {
            entity.Property(e => e.BasicDetailsId).HasColumnName("BasicDetails_Id");
            entity.Property(e => e.CardSchemeEng).HasMaxLength(50);
            entity.Property(e => e.MadaHostAuthcount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_AUTHCount");
            entity.Property(e => e.MadaHostAutheng)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_AUTHEng");
            entity.Property(e => e.MadaHostAuthtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_AUTHTotalAmount");
            entity.Property(e => e.MadaHostCadvcount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_CADVCount");
            entity.Property(e => e.MadaHostCadveng)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_CADVEng");
            entity.Property(e => e.MadaHostCadvtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_CADVTotalAmount");
            entity.Property(e => e.MadaHostEnglishName)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_EnglishName");
            entity.Property(e => e.MadaHostNaqdcount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_NAQDCount");
            entity.Property(e => e.MadaHostNaqdeng)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_NAQDEng");
            entity.Property(e => e.MadaHostNaqdtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_NAQDTotalAmount");
            entity.Property(e => e.MadaHostTotalcrcount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALCRCount");
            entity.Property(e => e.MadaHostTotalcreng)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALCREng");
            entity.Property(e => e.MadaHostTotalcrtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALCRTotalAmount");
            entity.Property(e => e.MadaHostTotaldbcount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALDBCount");
            entity.Property(e => e.MadaHostTotaldbeng)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALDBEng");
            entity.Property(e => e.MadaHostTotaldbtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("MadaHOST_TOTALDBTotalAmount");
            entity.Property(e => e.PosterminalArabicName)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_ArabicName");
            entity.Property(e => e.PosterminalAuthcount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_AUTHCount");
            entity.Property(e => e.PosterminalAutheng)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_AUTHEng");
            entity.Property(e => e.PosterminalAuthtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_AUTHTotalAmount");
            entity.Property(e => e.PosterminalCadvcount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_CADVCount");
            entity.Property(e => e.PosterminalCadveng)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_CADVEng");
            entity.Property(e => e.PosterminalCadvtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_CADVTotalAmount");
            entity.Property(e => e.PosterminalEnglishName)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_EnglishName");
            entity.Property(e => e.PosterminalNaqdcount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_NAQDCount");
            entity.Property(e => e.PosterminalNaqdeng)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_NAQDEng");
            entity.Property(e => e.PosterminalNaqdtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_NAQDTotalAmount");
            entity.Property(e => e.PosterminalTotalcrcount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALCRCount");
            entity.Property(e => e.PosterminalTotalcreng)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALCREng");
            entity.Property(e => e.PosterminalTotalcrtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALCRTotalAmount");
            entity.Property(e => e.PosterminalTotaldbcount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALDBCount");
            entity.Property(e => e.PosterminalTotaldbeng)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALDBEng");
            entity.Property(e => e.PosterminalTotaldbtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTerminal_TOTALDBTotalAmount");
            entity.Property(e => e.PosterminaldetailsCompcount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_COMPCount");
            entity.Property(e => e.PosterminaldetailsCompeng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_COMPEng");
            entity.Property(e => e.PosterminaldetailsComptotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_COMPTotalAmount");
            entity.Property(e => e.PosterminaldetailsEnglishName)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_EnglishName");
            entity.Property(e => e.PosterminaldetailsPoffcount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_POFFCount");
            entity.Property(e => e.PosterminaldetailsPoffeng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_POFFEng");
            entity.Property(e => e.PosterminaldetailsPofftotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_POFFTotalAmount");
            entity.Property(e => e.PosterminaldetailsPoncount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PONCount");
            entity.Property(e => e.PosterminaldetailsPoneng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PONEng");
            entity.Property(e => e.PosterminaldetailsPontotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PONTotalAmount");
            entity.Property(e => e.PosterminaldetailsPurnaqdcount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PURNAQDCount");
            entity.Property(e => e.PosterminaldetailsPurnaqdeng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PURNAQDEng");
            entity.Property(e => e.PosterminaldetailsPurnaqdtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_PURNAQDTotalAmount");
            entity.Property(e => e.PosterminaldetailsRefundcount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REFUNDCount");
            entity.Property(e => e.PosterminaldetailsRefundeng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REFUNDEng");
            entity.Property(e => e.PosterminaldetailsRefundtotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REFUNDTotalAmount");
            entity.Property(e => e.PosterminaldetailsReversalcount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REVERSALCount");
            entity.Property(e => e.PosterminaldetailsReversaleng)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REVERSALEng");
            entity.Property(e => e.PosterminaldetailsReversaltotalAmount)
                .HasMaxLength(50)
                .HasColumnName("POSTERMINALDETAILS_REVERSALTotalAmount");

            entity.HasOne(d => d.BasicDetails).WithMany(p => p.ReconciliationXmlOtherDetails)
                .HasForeignKey(d => d.BasicDetailsId)
                .HasConstraintName("FK_ReconciliationXmlOtherDetails_ReconciliationXmlBasicDetails");
        });

        modelBuilder.Entity<ReportRequest>(entity =>
        {
            entity.ToTable("ReportRequest");

            entity.Property(e => e.ExecuteTime).HasMaxLength(50);
            entity.Property(e => e.IRequestDateTime).HasColumnName("iRequestDateTime");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.ReportEndDateTime).HasMaxLength(50);
            entity.Property(e => e.ReportStartDateTime).HasMaxLength(50);
            entity.Property(e => e.ReportType).HasMaxLength(50);
            entity.Property(e => e.RequestDateTime).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Retailer).WithMany(p => p.ReportRequests)
                .HasForeignKey(d => d.RetailerId)
                .HasConstraintName("FK_ReportRequest_Retailer");

            entity.HasOne(d => d.User).WithMany(p => p.ReportRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ReportRequest_Users");
        });

        modelBuilder.Entity<ReportRequestDetail>(entity =>
        {
            entity.HasIndex(e => e.ReportRequestId, "IX_ReportRequestDetails_ReportRequestId");

            entity.HasOne(d => d.ReportRequest).WithMany(p => p.ReportRequestDetails).HasForeignKey(d => d.ReportRequestId);
        });

        modelBuilder.Entity<ReportRequestTerminal>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ReportRequestTerminal");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.RportRequest).WithMany()
                .HasForeignKey(d => d.RportRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportRequestTerminal_ReportRequest");
        });

        modelBuilder.Entity<Retailer>(entity =>
        {
            entity.ToTable("Retailer");

            entity.Property(e => e.AccessCode)
                .HasMaxLength(50)
                .HasColumnName("Access_Code");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<ShortLink>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("ShortLink");

            entity.Property(e => e.TransactionId)
                .ValueGeneratedNever()
                .HasColumnName("Transaction_Id");
            entity.Property(e => e.ShortLink1).HasColumnName("ShortLink");
            entity.Property(e => e.Smscounter)
                .HasDefaultValue(1)
                .HasColumnName("SMSCounter");
            entity.Property(e => e.UniquLink).HasMaxLength(50);
        });

        modelBuilder.Entity<SpecialUser>(entity =>
        {
            entity.Property(e => e.EndDate).HasMaxLength(50);
            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.StartDate).HasMaxLength(50);
            entity.Property(e => e.UserIdGuid).HasColumnName("UserIdGUID");
        });

        modelBuilder.Entity<Table1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Table_1");

            entity.Property(e => e.Ljhljhklj)
                .HasMaxLength(450)
                .HasColumnName("ljhljhklj");
            entity.Property(e => e.Lkhnlknljkh)
                .HasMaxLength(450)
                .HasColumnName("lkhnlknljkh");
        });

        modelBuilder.Entity<TempOriginalXml>(entity =>
        {
            entity.ToTable("TempOriginalXML");

            entity.Property(e => e.ForceRead).HasDefaultValue(false);
            entity.Property(e => e.IsSent)
                .HasDefaultValue(false)
                .HasColumnName("isSent");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXML");
            entity.Property(e => e.ServiceName).HasMaxLength(50);
        });

        modelBuilder.Entity<TempOriginalXml2>(entity =>
        {
            entity.ToTable("TempOriginalXML2");

            entity.Property(e => e.ForceRead).HasDefaultValue(false);
            entity.Property(e => e.IsSent)
                .HasDefaultValue(false)
                .HasColumnName("isSent");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXML");
            entity.Property(e => e.ServiceName).HasMaxLength(50);
        });

        modelBuilder.Entity<TempOriginalXmldefault>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TempOriginalXMLDefault_Old8");

            entity.ToTable("TempOriginalXMLDefault");

            entity.Property(e => e.ForceRead).HasDefaultValue(false);
            entity.Property(e => e.IsSent)
                .HasDefaultValue(false)
                .HasColumnName("isSent");
            entity.Property(e => e.RetailerId)
                .HasDefaultValue(13)
                .HasColumnName("Retailer_Id");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXML");
            entity.Property(e => e.ServiceName).HasMaxLength(50);
        });

        modelBuilder.Entity<TempOriginalXmldefaultMobily>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TempOriginalXMLDefault__Mobily_Old2");

            entity.ToTable("TempOriginalXMLDefault_Mobily");

            entity.Property(e => e.ForceRead).HasDefaultValue(false);
            entity.Property(e => e.IsSent)
                .HasDefaultValue(false)
                .HasColumnName("isSent");
            entity.Property(e => e.RetailerId)
                .HasDefaultValue(13)
                .HasColumnName("Retailer_Id");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXML");
            entity.Property(e => e.ServiceName).HasMaxLength(50);
        });

        modelBuilder.Entity<Terminal>(entity =>
        {
            entity.ToTable("Terminal");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ILastReconciliationDate).HasColumnName("iLastReconciliationDate");
            entity.Property(e => e.ILastResponseDateTime).HasColumnName("iLastResponseDateTime");
            entity.Property(e => e.ILastTicketCreateDateTime).HasColumnName("iLastTicketCreateDateTime");
            entity.Property(e => e.ILastTransactionDate).HasColumnName("iLastTransactionDate");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.LastReconciliationDate).HasMaxLength(50);
            entity.Property(e => e.LastResponse).HasMaxLength(50);
            entity.Property(e => e.LastResponseDateTime).HasMaxLength(50);
            entity.Property(e => e.LastResponseRemarks).HasMaxLength(50);
            entity.Property(e => e.LastTicketCreateDateTime).HasMaxLength(50);
            entity.Property(e => e.LastTicketType).HasMaxLength(50);
            entity.Property(e => e.LastTransactionDate).HasMaxLength(50);
            entity.Property(e => e.LevelId).HasColumnName("Level_Id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("-");
            entity.Property(e => e.NetworkId).HasColumnName("Network_Id");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.TerminalTypeId).HasColumnName("Terminal_Type_Id");

            entity.HasOne(d => d.BankAccount).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.BankAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminal_BankAccounts");

            entity.HasOne(d => d.Level).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminal_Level");

            entity.HasOne(d => d.Network).WithMany(p => p.TerminalNetworks)
                .HasForeignKey(d => d.NetworkId)
                .HasConstraintName("FK_Terminal_Network");

            entity.HasOne(d => d.Retailer).WithMany(p => p.Terminals)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Terminal_Retailer");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.TerminalTerminalTypes)
                .HasForeignKey(d => d.TerminalTypeId)
                .HasConstraintName("FK_Terminal_TerminalType");
        });

        modelBuilder.Entity<TerminalDetail>(entity =>
        {
            entity.HasIndex(e => new { e.TerminalId, e.TerminalId16, e.TerminalSn }, "unique_col1_col2_col3").IsUnique();

            entity.Property(e => e.Apn)
                .HasMaxLength(50)
                .HasColumnName("APN");
            entity.Property(e => e.ArchiveServiceVer).HasMaxLength(50);
            entity.Property(e => e.BankId).HasMaxLength(50);
            entity.Property(e => e.CrNumber)
                .HasMaxLength(50)
                .HasColumnName("CR_Number");
            entity.Property(e => e.HeartbeatType).HasMaxLength(50);
            entity.Property(e => e.Latitude).HasMaxLength(50);
            entity.Property(e => e.Longitude).HasMaxLength(50);
            entity.Property(e => e.MadaVer).HasMaxLength(50);
            entity.Property(e => e.Nsp)
                .HasMaxLength(50)
                .HasColumnName("NSP");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.SimSn)
                .HasMaxLength(50)
                .HasColumnName("SimSN");
            entity.Property(e => e.TerminalId16).HasColumnName("TerminalId_16");
            entity.Property(e => e.TerminalSn)
                .HasMaxLength(50)
                .HasColumnName("TerminalSN");
            entity.Property(e => e.TerminalType).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasMaxLength(50);
        });

        modelBuilder.Entity<TicketStatus>(entity =>
        {
            entity.ToTable("TicketStatus");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TotalPayment>(entity =>
        {
            entity.ToTable("TotalPayment");

            entity.Property(e => e.ApprovedAmount).HasMaxLength(50);
            entity.Property(e => e.DeclinedAmount).HasMaxLength(50);
            entity.Property(e => e.IToDate).HasColumnName("iToDate");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.SToDate)
                .HasMaxLength(50)
                .HasColumnName("sToDate");
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.Retailer).WithMany(p => p.TotalPayments)
                .HasForeignKey(d => d.RetailerId)
                .HasConstraintName("FK_TotalPayment_Retailer");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId)
                .HasName("PK_Transaction1")
                .IsClustered(false);

            entity.ToTable("Transaction");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.ApprovalCode).HasMaxLength(50);
            entity.Property(e => e.BankSettlementId).HasDefaultValue(1);
            entity.Property(e => e.CardId).HasMaxLength(50);
            entity.Property(e => e.CardScheme).HasMaxLength(50);
            entity.Property(e => e.Cc).HasColumnName("CC");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.EndDateTime).HasMaxLength(50);
            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.InsertDateTime).HasDefaultValue(0L);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.ReconId).HasColumnName("Recon_Id");
            entity.Property(e => e.Rnn)
                .HasMaxLength(50)
                .HasColumnName("RNN");
            entity.Property(e => e.SEndDateTime)
                .HasMaxLength(50)
                .HasColumnName("sEndDateTime");
            entity.Property(e => e.SStartDateTime)
                .HasMaxLength(50)
                .HasColumnName("sStartDateTime");
            entity.Property(e => e.Stan)
                .HasMaxLength(50)
                .HasColumnName("STAN");
            entity.Property(e => e.StartDateTime).HasMaxLength(50);
            entity.Property(e => e.StatusCode).HasMaxLength(50);
            entity.Property(e => e.TransactionType).HasMaxLength(50);
        });

        modelBuilder.Entity<TransactionNew>(entity =>
        {
            entity.HasKey(e => e.TransactionId).IsClustered(false);

            entity.ToTable("Transaction_New");

            entity.HasIndex(e => new { e.PartitionDate, e.ApprovalCode }, "ApprovalCode_Index");

            entity.HasIndex(e => new { e.PartitionDate, e.IStartDateTime }, "DateIndex");

            entity.HasIndex(e => e.PartitionDate, "PK_TransactionTableByMonth").IsClustered();

            entity.HasIndex(e => new { e.PartitionDate, e.Rnn }, "RNN_Index");

            entity.HasIndex(e => new { e.PartitionDate, e.ReconId }, "ReconId_Index");

            entity.HasIndex(e => new { e.PartitionDate, e.StatusCode }, "StatusCode_Index");

            entity.HasIndex(e => new { e.PartitionDate, e.TerminalId }, "TerminalId_Index");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
            entity.Property(e => e.Amount).HasMaxLength(50);
            entity.Property(e => e.ApprovalCode).HasMaxLength(50);
            entity.Property(e => e.BankSettlementId).HasDefaultValue(1);
            entity.Property(e => e.CardId).HasMaxLength(50);
            entity.Property(e => e.CardScheme).HasMaxLength(50);
            entity.Property(e => e.Cc).HasColumnName("CC");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.EndDateTime).HasMaxLength(50);
            entity.Property(e => e.IEndDateTime).HasColumnName("iEndDateTime");
            entity.Property(e => e.IStartDateTime).HasColumnName("iStartDateTime");
            entity.Property(e => e.InsertDateTime).HasDefaultValue(0L);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.ReconId).HasColumnName("Recon_Id");
            entity.Property(e => e.Rnn)
                .HasMaxLength(50)
                .HasColumnName("RNN");
            entity.Property(e => e.SEndDateTime)
                .HasMaxLength(50)
                .HasColumnName("sEndDateTime");
            entity.Property(e => e.SStartDateTime)
                .HasMaxLength(50)
                .HasColumnName("sStartDateTime");
            entity.Property(e => e.Stan)
                .HasMaxLength(50)
                .HasColumnName("STAN");
            entity.Property(e => e.StartDateTime).HasMaxLength(50);
            entity.Property(e => e.StatusCode).HasMaxLength(50);
            entity.Property(e => e.TransactionType).HasMaxLength(50);
            entity.Property(e => e.XmlReceipet).HasMaxLength(200);
        });

        modelBuilder.Entity<TransactionsBonat>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Transact__9A8D56058DB8DB30");

            entity.ToTable("Transactions_Bonat");

            entity.Property(e => e.TransactionId)
                .ValueGeneratedNever()
                .HasColumnName("Transaction_Id");
            entity.Property(e => e.IsFailure)
                .HasDefaultValue(false)
                .HasColumnName("isFailure");
            entity.Property(e => e.IsSend)
                .HasDefaultValue(false)
                .HasColumnName("isSend");
            entity.Property(e => e.Note).HasMaxLength(250);
        });

        modelBuilder.Entity<TransactionsEMcRey>(entity =>
        {
            entity.ToTable("Transactions_eMcREY");

            entity.Property(e => e.IsSend).HasColumnName("isSend");
            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<TransactionsFoodic>(entity =>
        {
            entity.ToTable("Transactions_Foodics");

            entity.Property(e => e.IsSend).HasColumnName("isSend");
            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<TransactionsXmlDetail>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK_TransactionsXmlDetails_1");

            entity.Property(e => e.TransactionId)
                .ValueGeneratedNever()
                .HasColumnName("Transaction_Id");
            entity.Property(e => e.Ac)
                .HasMaxLength(50)
                .HasColumnName("AC");
            entity.Property(e => e.Aci)
                .HasMaxLength(50)
                .HasColumnName("ACI");
            entity.Property(e => e.AddressArb1)
                .HasMaxLength(50)
                .HasColumnName("address_arb_1");
            entity.Property(e => e.AddressEng1)
                .HasMaxLength(50)
                .HasColumnName("address_eng_1");
            entity.Property(e => e.Aid)
                .HasMaxLength(50)
                .HasColumnName("AID");
            entity.Property(e => e.BankId).HasMaxLength(50);
            entity.Property(e => e.CardExpiryDate).HasMaxLength(50);
            entity.Property(e => e.CardSchemeAr)
                .HasMaxLength(50)
                .HasColumnName("CardSchemeAR");
            entity.Property(e => e.CardSchemeEn)
                .HasMaxLength(50)
                .HasColumnName("CardSchemeEN");
            entity.Property(e => e.CardholderVerificationAr)
                .HasMaxLength(50)
                .HasColumnName("CardholderVerificationAR");
            entity.Property(e => e.CardholderVerificationEn)
                .HasMaxLength(50)
                .HasColumnName("CardholderVerificationEN");
            entity.Property(e => e.Cvr)
                .HasMaxLength(50)
                .HasColumnName("CVR");
            entity.Property(e => e.DownloadPhone)
                .HasMaxLength(50)
                .HasColumnName("download_phone");
            entity.Property(e => e.Fpan)
                .HasMaxLength(50)
                .HasColumnName("FPAN");
            entity.Property(e => e.Kid)
                .HasMaxLength(50)
                .HasColumnName("KID");
            entity.Property(e => e.Mcc)
                .HasMaxLength(50)
                .HasColumnName("MCC");
            entity.Property(e => e.Par)
                .HasMaxLength(50)
                .HasColumnName("PAR");
            entity.Property(e => e.PosEntryMode).HasMaxLength(50);
            entity.Property(e => e.ResponseCode).HasMaxLength(50);
            entity.Property(e => e.ResponseMessageArabic).HasMaxLength(50);
            entity.Property(e => e.ResponseMessageEnglish).HasMaxLength(50);
            entity.Property(e => e.ResultAr)
                .HasMaxLength(50)
                .HasColumnName("ResultAR");
            entity.Property(e => e.ResultEn)
                .HasMaxLength(50)
                .HasColumnName("ResultEN");
            entity.Property(e => e.RetailerNameArb).HasMaxLength(50);
            entity.Property(e => e.RetailerNameEng).HasMaxLength(50);
            entity.Property(e => e.TerminalId16).HasMaxLength(50);
            entity.Property(e => e.TransactionTypeAr).HasMaxLength(50);
            entity.Property(e => e.Tsi)
                .HasMaxLength(50)
                .HasColumnName("TSI");
            entity.Property(e => e.Tvr)
                .HasMaxLength(50)
                .HasColumnName("TVR");
            entity.Property(e => e.VasData).HasMaxLength(200);
            entity.Property(e => e.Version).HasMaxLength(50);

            entity.HasOne(d => d.Transaction).WithOne(p => p.TransactionsXmlDetail)
                .HasForeignKey<TransactionsXmlDetail>(d => d.TransactionId)
                .HasConstraintName("FK_TransactionsXmlDetails_Transaction");
        });

        modelBuilder.Entity<TransactionsXmlStcpay>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("TransactionsXml_STCPAY");

            entity.Property(e => e.TransactionId)
                .ValueGeneratedNever()
                .HasColumnName("Transaction_Id");
            entity.Property(e => e.IsSendToStc)
                .HasDefaultValue(false)
                .HasColumnName("isSendToSTC");
            entity.Property(e => e.TransactionXml).HasColumnName("Transaction_Xml");
        });

        modelBuilder.Entity<UnProcessedXml>(entity =>
        {
            entity.ToTable("UnProcessedXML");

            entity.Property(e => e.IsArchive)
                .HasDefaultValue(true)
                .HasColumnName("isArchive");
            entity.Property(e => e.IsChecked)
                .HasDefaultValue(false)
                .HasColumnName("isChecked");
            entity.Property(e => e.SDateTime)
                .HasMaxLength(50)
                .HasColumnName("sDateTime");
            entity.Property(e => e.SXml).HasColumnName("sXml");
        });

        modelBuilder.Entity<UpdateReconId>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UpdateReconId");

            entity.Property(e => e.ReconId).HasColumnName("Recon_Id");
            entity.Property(e => e.Rrn)
                .HasMaxLength(50)
                .HasColumnName("RRN");
        });

        modelBuilder.Entity<UpdateTransactionStatusPrevious2Month>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UpdateTransactionStatusPrevious2Month");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<UpdateTransactionStatusPrevious3Month>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UpdateTransactionStatusPrevious3Month");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<UpdateTransactionStatusPreviousMonth>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UpdateTransactionStatusPreviousMonth");

            entity.Property(e => e.TransactionId).HasColumnName("Transaction_Id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.HashedPassword)
                .HasMaxLength(150)
                .HasColumnName("Hashed_Password");
            entity.Property(e => e.IsAdmin).HasColumnName("isAdmin");
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.PushNotification).HasDefaultValue(false);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.StatisticIsProcessing).HasDefaultValue(false);
            entity.Property(e => e.UserName).HasMaxLength(150);

            entity.HasOne(d => d.Retailer).WithMany(p => p.Users)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Retailer");

            entity.HasOne(d => d.UserGroup).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserGroupId)
                .HasConstraintName("FK_Users_UserGroup");

            //entity.HasMany(d => d.Levels).WithMany(p => p.Users)
            //    .UsingEntity<Dictionary<string, object>>(
            //        "UserLevel",
            //        r => r.HasOne<Level>().WithMany()
            //            .HasForeignKey("LevelId")
            //            .OnDelete(DeleteBehavior.ClientSetNull)
            //            .HasConstraintName("FK_UsersLevel_Level"),
            //        l => l.HasOne<User>().WithMany()
            //            .HasForeignKey("UserId")
            //            .HasConstraintName("FK_UsersLevel_Users"),
            //        j =>
            //        {
            //            j.HasKey("UserId", "LevelId");
            //            j.ToTable("UserLevel");
            //        });

        });

        modelBuilder.Entity<UserGroup>(entity =>
        {
            entity.ToTable("UserGroup");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<UserLevel>(entity =>
        {
            entity.ToTable("UserLevel");

            entity.HasKey(e => new { e.UserId, e.LevelId });

            // User
            entity.HasOne(ul => ul.User)
                  .WithMany(u => u.UserLevels)
                  .HasForeignKey(ul => ul.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Level
            entity.HasOne(ul => ul.Level)
                  .WithMany(l => l.UserLevels)
                  .HasForeignKey(ul => ul.LevelId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserPrivilege>(entity =>
        {
            entity.Property(e => e.AllowEditLevel).HasDefaultValue(false);
            entity.Property(e => e.BankAccountsPage).HasDefaultValue(false);
            entity.Property(e => e.BankSettlement).HasDefaultValue(false);
            entity.Property(e => e.BranchesPage).HasDefaultValue(false);
            entity.Property(e => e.DashboardPage).HasDefaultValue(true);
            entity.Property(e => e.MaintenancePage).HasDefaultValue(false);
            entity.Property(e => e.MobileApp).HasDefaultValue(false);
            entity.Property(e => e.OurServicesPage).HasDefaultValue(false);
            entity.Property(e => e.ReconciliationPage).HasDefaultValue(true);
            entity.Property(e => e.ReportPage).HasDefaultValue(true);
            entity.Property(e => e.TerminalPage).HasDefaultValue(false);
            entity.Property(e => e.TransactionPage).HasDefaultValue(true);

            entity.HasOne(d => d.Retailer).WithMany(p => p.UserPrivileges)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPrivileges_Retailer");

            entity.HasOne(d => d.User).WithMany(p => p.UserPrivileges)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserPrivileges_Users");
        });

        modelBuilder.Entity<ValidateTerminal>(entity =>
        {
            entity.ToTable("ValidateTerminal");

            entity.Property(e => e.CheckDateTime).HasMaxLength(50);
            entity.Property(e => e.CustomerFileUrl).HasMaxLength(250);
            entity.Property(e => e.HelpDeskFileUrl).HasMaxLength(250);
            entity.Property(e => e.ICheckDateTime).HasColumnName("iCheckDateTime");
            entity.Property(e => e.IRequestDateTime).HasColumnName("iRequestDateTime");
            entity.Property(e => e.IsChecked)
                .HasDefaultValue(false)
                .HasColumnName("isChecked");
            entity.Property(e => e.RequestDateTime).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
        });

        modelBuilder.Entity<VerifyCode>(entity =>
        {
            entity.ToTable("VerifyCode");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.ExpiryDate).HasMaxLength(50);
            entity.Property(e => e.IExpiryDate).HasColumnName("iExpiryDate");
            entity.Property(e => e.IValidityDate).HasColumnName("iValidityDate");
            entity.Property(e => e.IsUsed).HasColumnName("isUsed");
            entity.Property(e => e.RetailerId).HasColumnName("Retailer_Id");
            entity.Property(e => e.UserId).HasColumnName("User_Id");
            entity.Property(e => e.ValidityDate).HasMaxLength(50);

            entity.HasOne(d => d.Retailer).WithMany(p => p.VerifyCodes)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VerifyCode_Retailer");

            entity.HasOne(d => d.User).WithMany(p => p.VerifyCodes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_VerifyCode_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
