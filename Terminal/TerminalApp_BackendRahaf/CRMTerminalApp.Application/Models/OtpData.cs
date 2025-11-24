using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class OtpData
{
    public int OtpId { get; set; }

    public int? TerminalId { get; set; }

    public string? TRSN { get; set; }

    public string? MoblieNumber { get; set; }

    public string? OtpCode { get; set; }

    public string? CreatedDateTime { get; set; }

    public int? CreatedBy { get; set; }

    public bool? isSend { get; set; }

    public int? TerminalActivationStatus { get; set; }

    public string? TerminalSerialNo { get; set; }

    public virtual Users? CreatedByNavigation { get; set; }
}
