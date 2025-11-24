using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankUserLevel
{
    public int UserId { get; set; }

    public int LevelId { get; set; }

    public int LevelRootId { get; set; }

    public virtual Level Level { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
