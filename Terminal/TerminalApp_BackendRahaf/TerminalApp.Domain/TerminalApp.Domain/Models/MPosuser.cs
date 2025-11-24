using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MPosuser
{
    public int Id { get; set; }

    public string? CommercialRegister { get; set; }

    public string? IdNumber { get; set; }

    public string? Mobile { get; set; }

    public string? SerialNumber { get; set; }

    public string? Tid { get; set; }

    public string? UserName { get; set; }

    public string? HashedPassword { get; set; }
}
