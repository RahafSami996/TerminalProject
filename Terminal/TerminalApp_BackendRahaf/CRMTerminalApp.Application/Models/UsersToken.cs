using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class UsersToken
{
    public int UserId { get; set; }

    public string? UserToken { get; set; }
}
