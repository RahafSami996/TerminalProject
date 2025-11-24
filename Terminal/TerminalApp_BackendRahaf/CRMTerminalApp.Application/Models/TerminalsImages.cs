using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalsImages
{
    public int ImageId { get; set; }

    public int TerminalId { get; set; }

    public bool IsValid { get; set; }

    public string? CreateDateTime { get; set; }

    public int? CreatedBy { get; set; }

    public string? ImageFilePath { get; set; }

    public bool Expired { get; set; }

    public virtual Terminals Terminal { get; set; } = null!;
}
