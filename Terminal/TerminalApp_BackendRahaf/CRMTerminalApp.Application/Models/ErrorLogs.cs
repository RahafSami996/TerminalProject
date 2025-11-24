using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ErrorLogs
{
    public long ErrorId { get; set; }

    public string? AssemblyName { get; set; }

    public string? MethodName { get; set; }

    public string? ErrorContent { get; set; }

    public string? DateTime { get; set; }
}
