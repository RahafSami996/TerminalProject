using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalsPaperQuantity
{
    public int ID { get; set; }

    public int TerminalId { get; set; }

    public int? TerminalsCount { get; set; }

    public int PaperRollsQuantity { get; set; }

    public string? Retailer_Telephone { get; set; }

    public virtual Terminals Terminal { get; set; } = null!;
}
