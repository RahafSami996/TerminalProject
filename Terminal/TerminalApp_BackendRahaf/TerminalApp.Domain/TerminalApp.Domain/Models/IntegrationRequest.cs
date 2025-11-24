using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class IntegrationRequest
{
    public int Id { get; set; }

    public string? Tid { get; set; }

    public string? Sn { get; set; }

    public string? OrderId { get; set; }

    public string? Amount { get; set; }

    public string? InsertDateTime { get; set; }

    public long? IInsertDateTime { get; set; }

    public int? Status { get; set; }

    public bool? IsCanceled { get; set; }

    public string? CancelDateTime { get; set; }

    public long? ICancelDateTime { get; set; }

    public bool? IsExpired { get; set; }

    public string? ExpiredDateTime { get; set; }

    public long? IExpiredDateTime { get; set; }

    public string? Rrn { get; set; }

    public int? RetailerId { get; set; }
}
