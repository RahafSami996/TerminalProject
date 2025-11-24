using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Notice
{
    public int Id { get; set; }

    public string? MsgEng { get; set; }

    public string? MsgAr { get; set; }

    public int? UserId { get; set; }

    public int? GroupId { get; set; }

    public bool? IsHide { get; set; }

    public string? TitleEng { get; set; }

    public string? TitleAr { get; set; }

    public string? PageName { get; set; }
}
