using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class UserLevel
{
    public int UserId { get; set; }

    public int LevelId { get; set; }
    public User User { get; set; }
    public Level Level { get; set; }

}
