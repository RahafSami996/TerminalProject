using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class LoginOTP
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public string OtpCode { get; set; } = null!;

    public DateTime ExpiryTime { get; set; }

    public DateTime CreateDate { get; set; }

    public bool isSend { get; set; }

    public virtual Users User { get; set; } = null!;
}
