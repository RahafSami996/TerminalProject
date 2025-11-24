using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TransactionsFoodic
{
    public long Id { get; set; }

    public long TransactionId { get; set; }

    public bool IsSend { get; set; }
}
