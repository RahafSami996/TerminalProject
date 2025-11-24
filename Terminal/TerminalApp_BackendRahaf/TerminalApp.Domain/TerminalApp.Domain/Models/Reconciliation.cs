using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Reconciliation
{
    public long ReconId { get; set; }

    public long? MarchentId { get; set; }

    public long TerminalId { get; set; }

    public string? StartDateTime { get; set; }

    public string? EndDateTime { get; set; }

    public string? BankId { get; set; }

    public long? IStartDateTime { get; set; }

    public long? IEndDateTime { get; set; }

    public string? SStartDateTime { get; set; }

    public string? SEndDateTime { get; set; }

    public string? XmlReceipet { get; set; }

    public bool? IsRead { get; set; }

    public bool? IsFailure { get; set; }

    public int? RetryCount { get; set; }

    public bool? IsReadNewVersion { get; set; }

    public string? ReconciliationStatus { get; set; }

    public string? ReconciliationStan { get; set; }

    public bool? ForceRead { get; set; }

    public virtual ICollection<ReconciliationXmlBasicDetail> ReconciliationXmlBasicDetails { get; set; } = new List<ReconciliationXmlBasicDetail>();
}
