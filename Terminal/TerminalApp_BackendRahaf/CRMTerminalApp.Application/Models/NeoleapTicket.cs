using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class NeoleapTicket
{
    public long TicketId { get; set; }

    public string ReferanceId { get; set; } = null!;

    public long LastTicketResponseId { get; set; }

    public int isSync { get; set; }

    public bool isOTPTrquerd { get; set; }

    public string? OTP { get; set; }

    public long? NeoLeapTicketId { get; set; }

    public string? NeoLeapCaseNumber { get; set; }
}
