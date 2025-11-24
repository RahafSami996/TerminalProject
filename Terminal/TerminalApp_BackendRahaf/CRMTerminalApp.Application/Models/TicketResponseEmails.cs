using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketResponseEmails
{
    public long TicketResponseEmailId { get; set; }

    public int TerminalId { get; set; }

    public long TicketId { get; set; }

    public int BankId { get; set; }

    public string TicketResponseEmailBankRequestNo { get; set; } = null!;

    public bool? TicketResponseEmailIsSent { get; set; }
}
