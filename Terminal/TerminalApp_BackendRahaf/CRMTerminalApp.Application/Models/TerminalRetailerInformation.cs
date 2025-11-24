using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalRetailerInformation
{
    public int TerminalId { get; set; }

    public string? RetailerCategoryCluster { get; set; }

    public int? RetailerCategoryId { get; set; }

    public int? RetailerSubCategoryId { get; set; }

    public string? TermianlServiceType { get; set; }

    public string? TerminalIndependency { get; set; }

    public string? TerminalPinPad { get; set; }

    public string? TerminalPosStand { get; set; }

    public string? TerminalCoorX { get; set; }

    public string? TerminalCoorY { get; set; }

    public string? TerminalClass { get; set; }

    public string? CablingStatus { get; set; }

    public string? SecurityShield { get; set; }

    public string? CustomerGuide { get; set; }

    public string? Stickers { get; set; }

    public virtual Terminals Terminal { get; set; } = null!;
}
