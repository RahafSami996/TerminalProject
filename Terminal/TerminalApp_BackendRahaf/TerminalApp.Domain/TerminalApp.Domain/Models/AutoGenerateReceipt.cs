using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class AutoGenerateReceipt
{
    public long TransactionId { get; set; }

    public bool IsRead { get; set; }
}
