using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class AndroidErrorLogs
{
    public long LogId { get; set; }

    public string? ProjectName { get; set; }

    public string? FileName { get; set; }

    public string? DateAndTime { get; set; }

    public string? ExceptionDetails { get; set; }
}
