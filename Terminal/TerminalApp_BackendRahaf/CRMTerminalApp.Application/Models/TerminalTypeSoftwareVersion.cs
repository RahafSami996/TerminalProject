using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TerminalTypeSoftwareVersion
{
    public int Id { get; set; }

    public int TerminalTypeId { get; set; }

    public int SoftwareVersionId { get; set; }

    public virtual SoftwareVersions SoftwareVersion { get; set; } = null!;

    public virtual TerminalTypes TerminalType { get; set; } = null!;
}
