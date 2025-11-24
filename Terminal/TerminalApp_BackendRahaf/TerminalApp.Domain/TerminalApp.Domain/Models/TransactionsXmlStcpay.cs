using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TransactionsXmlStcpay
{
    public long TransactionId { get; set; }

    public string? TransactionXml { get; set; }

    public bool? IsSendToStc { get; set; }
}
