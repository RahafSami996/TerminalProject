using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class BankSettlement
{
    public int Id { get; set; }

    public string? ResultFilePath { get; set; }

    public string? BankExcelPath { get; set; }

    public string Date { get; set; } = null!;

    public long IDate { get; set; }

    public long RetailerId { get; set; }

    public int UserId { get; set; }
}
