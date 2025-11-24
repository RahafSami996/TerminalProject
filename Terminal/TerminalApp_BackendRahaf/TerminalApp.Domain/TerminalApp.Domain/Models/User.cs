using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class User
{
    public int Id { get; set; }

    public int RetailerId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Email { get; set; }

    public string HashedPassword { get; set; } = null!;

    public string? Phone { get; set; }

    public bool IsAdmin { get; set; }

    public bool? StatisticIsProcessing { get; set; }

    public int? UserGroupId { get; set; }

    public bool? PushNotification { get; set; }

    public int BankId { get; set; }

    public virtual ICollection<AspNetUser> AspNetUsers { get; set; } = new List<AspNetUser>();

    public virtual ICollection<BankUserLevel> BankUserLevels { get; set; } = new List<BankUserLevel>();

    public virtual ICollection<ReportRequest> ReportRequests { get; set; } = new List<ReportRequest>();

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual UserGroup? UserGroup { get; set; }

    public virtual ICollection<UserPrivilege> UserPrivileges { get; set; } = new List<UserPrivilege>();

    public virtual ICollection<VerifyCode> VerifyCodes { get; set; } = new List<VerifyCode>();

    public virtual ICollection<Level> Levels { get; set; } = new List<Level>();
    public ICollection<UserLevel> UserLevels { get; set; }
}
