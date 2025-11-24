using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Level
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Lft { get; set; }

    public int Rgt { get; set; }

    public int RetailerId { get; set; }

    public string? Code { get; set; }

    public string? StartTime { get; set; }

    public string? EndTime { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<BankUserLevel> BankUserLevels { get; set; } = new List<BankUserLevel>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<Terminal> Terminals { get; set; } = new List<Terminal>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<UserLevel> UserLevels { get; set; }
}
