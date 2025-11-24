using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Retailers
{
    public long RetailerId { get; set; }

    public long MainAreaId { get; set; }

    public string? RetailerName { get; set; }

    public string? RetailerContactName { get; set; }

    public string? RetailerMobile { get; set; }

    public string? RetailerTelephone { get; set; }

    public string? RetailerExtraTelephone { get; set; }

    public string? RetailerFax { get; set; }

    public bool? RetailerIsVIP { get; set; }

    public string? RetailerAddress { get; set; }

    public string? RetailerBanklId { get; set; }

    public string? RetailerBankCoordinator { get; set; }

    public bool? RetailerIsDeleted { get; set; }

    public int? InterSoftRetailerId { get; set; }

    public string? CRNumber { get; set; }

    public string? BranchNo { get; set; }

    public virtual MainAreas MainArea { get; set; } = null!;

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();

    public virtual ICollection<TerminalsUpdateHistory> TerminalsUpdateHistory { get; set; } = new List<TerminalsUpdateHistory>();

    public virtual ICollection<Ticktes> Ticktes { get; set; } = new List<Ticktes>();
}
