using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Images
{
    public int ImageId { get; set; }

    public byte[] Image { get; set; } = null!;

    public string? CreateBy { get; set; }

    public string? CreateDateTime { get; set; }

    public bool? IsValid { get; set; }

    public bool? Flag { get; set; }
}
