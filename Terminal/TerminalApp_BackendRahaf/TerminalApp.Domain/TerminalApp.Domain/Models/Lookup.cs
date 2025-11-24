using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class Lookup
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? LookupId { get; set; }

    public string? LookupName { get; set; }

    public string? Code { get; set; }

    public bool? TemplateAvailable { get; set; }

    public virtual ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();

    public virtual ICollection<BankTemplate> BankTemplates { get; set; } = new List<BankTemplate>();

    public virtual ICollection<Terminal> TerminalNetworks { get; set; } = new List<Terminal>();

    public virtual ICollection<Terminal> TerminalTerminalTypes { get; set; } = new List<Terminal>();
}
