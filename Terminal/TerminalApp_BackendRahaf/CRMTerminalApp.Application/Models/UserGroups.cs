using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class UserGroups
{
    public int UserGroupId { get; set; }

    public string? UserGroupName { get; set; }

    public virtual ICollection<Users> Users { get; set; } = new List<Users>();
}
