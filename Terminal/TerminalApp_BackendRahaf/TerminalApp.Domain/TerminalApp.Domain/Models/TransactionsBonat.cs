using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TransactionsBonat
{
    public long TransactionId { get; set; }

    public bool? IsSend { get; set; }

    public bool? IsFailure { get; set; }

    public string? Note { get; set; }

    public long? TerminalId { get; set; }
}
