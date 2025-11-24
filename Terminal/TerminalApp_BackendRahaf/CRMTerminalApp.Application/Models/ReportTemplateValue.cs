using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ReportTemplateValue
{
    public int Id { get; set; }

    public int ReportTemplateId { get; set; }

    public string Type { get; set; } = null!;

    public int? Value { get; set; }

    public long? ValueBigint { get; set; }

    public virtual ReportTemplate ReportTemplate { get; set; } = null!;
}
