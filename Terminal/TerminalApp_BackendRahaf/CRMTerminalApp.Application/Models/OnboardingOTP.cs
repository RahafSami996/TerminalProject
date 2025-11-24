using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class OnboardingOTP
{
    public int Id { get; set; }

    public string OtpCode { get; set; } = null!;

    public DateTime ExpiryTime { get; set; }

    public int GroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public bool isSend { get; set; }
}
