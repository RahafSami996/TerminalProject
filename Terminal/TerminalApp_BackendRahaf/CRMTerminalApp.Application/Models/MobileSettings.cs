using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MobileSettings
{
    public int Id { get; set; }

    public string? SettingKey { get; set; }

    public string? SettingValue { get; set; }
}
