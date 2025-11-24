using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalImages
{
    public int TerminalId { get; set; }

    public byte[]? Image1 { get; set; }

    public byte[]? Image2 { get; set; }

    public byte[]? Image3 { get; set; }

    public int? CreateBy { get; set; }

    public string? CreateDateTime { get; set; }

    public int? EditBy { get; set; }

    public string? EditDateTime { get; set; }

    public int? Flag { get; set; }
}
