using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Retailer
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? AccessCode { get; set; }

    public virtual ICollection<Audit> Audits { get; set; } = new List<Audit>();

    public virtual ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();

    public virtual ICollection<BankTemplate> BankTemplates { get; set; } = new List<BankTemplate>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<ReportRequest> ReportRequests { get; set; } = new List<ReportRequest>();

    public virtual ICollection<Terminal> Terminals { get; set; } = new List<Terminal>();

    public virtual ICollection<TotalPayment> TotalPayments { get; set; } = new List<TotalPayment>();

    public virtual ICollection<UserPrivilege> UserPrivileges { get; set; } = new List<UserPrivilege>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<VerifyCode> VerifyCodes { get; set; } = new List<VerifyCode>();
}
