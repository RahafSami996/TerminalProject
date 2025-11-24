using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class ReportRequest
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? RetailerId { get; set; }

    public string? ReportType { get; set; }

    public string? ReportStartDateTime { get; set; }

    public string? ReportEndDateTime { get; set; }

    public string? RequestDateTime { get; set; }

    public long? IRequestDateTime { get; set; }

    public string? ExecuteTime { get; set; }

    public string? Status { get; set; }

    public bool? IsRead { get; set; }

    public string? ReportUrl { get; set; }

    public virtual ICollection<ReportRequestDetail> ReportRequestDetails { get; set; } = new List<ReportRequestDetail>();

    public virtual Retailer? Retailer { get; set; }

    public virtual User? User { get; set; }
}
