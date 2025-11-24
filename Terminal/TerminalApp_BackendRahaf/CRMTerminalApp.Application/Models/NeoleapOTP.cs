using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NeoleapOTP
{
    public int Id { get; set; }

    public int TerminalId { get; set; }

    public string OTP { get; set; } = null!;

    public int CreatedBy { get; set; }

    public string CreatedDatetime { get; set; } = null!;

    public long iCreatedDatetime { get; set; }

    public virtual Users CreatedByNavigation { get; set; } = null!;

    public virtual Terminals Terminal { get; set; } = null!;
}
