using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReportRequestDetail
{
    public int Id { get; set; }

    public int ReportId { get; set; }

    public long TerminalIds { get; set; }

    public int? ReportRequestId { get; set; }

    public virtual ReportRequest? ReportRequest { get; set; }
}
