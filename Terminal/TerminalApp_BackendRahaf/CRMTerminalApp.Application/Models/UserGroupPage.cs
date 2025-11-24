using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class UserGroupPage
{
    public int Id { get; set; }

    public int PageNameId { get; set; }

    public int UserGroupId { get; set; }
}
