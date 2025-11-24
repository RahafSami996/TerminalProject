using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MobilePrivilege
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public bool? AllowAddResponse { get; set; }

    public bool? AllowOpenTicket { get; set; }

    public bool? AllowTransferTicket { get; set; }

    public bool? AllowShowTicketList { get; set; }

    public bool? AllowShowTicketHistory { get; set; }

    public bool? AllowGenerateQR { get; set; }

    public bool? AllowShowTerminalImageHistory { get; set; }

    public bool? AllowShowTerminalDetails { get; set; }

    public virtual Users User { get; set; } = null!;
}
