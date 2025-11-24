using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Bank
{
    public int BankId { get; set; }

    public string? BankName { get; set; }

    public string? BankEmails { get; set; }
}
