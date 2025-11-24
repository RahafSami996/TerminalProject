using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Simulator
{
    public int Id { get; set; }

    public int TerminalId { get; set; }

    public string TRSN { get; set; } = null!;

    public string CreateDatetime { get; set; } = null!;

    public int UserId { get; set; }

    public bool isSent { get; set; }

    public virtual Users User { get; set; } = null!;
}
