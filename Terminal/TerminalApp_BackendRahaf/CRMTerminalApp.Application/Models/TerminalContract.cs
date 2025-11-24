using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalContract
{
    public int Id { get; set; }

    public int Terminal_Id { get; set; }

    public string? Bank_Name { get; set; }

    public string? Terminal_Is_Active { get; set; }

    public string? Terminal_Status { get; set; }

    public string? Installation_Date { get; set; }

    public string? Contract_Type { get; set; }

    public string? PoNumber { get; set; }

    public string? Contract_Date { get; set; }

    public string? Invoice_Number { get; set; }

    public bool? isDeleted { get; set; }

    public virtual Terminals Terminal { get; set; } = null!;
}
