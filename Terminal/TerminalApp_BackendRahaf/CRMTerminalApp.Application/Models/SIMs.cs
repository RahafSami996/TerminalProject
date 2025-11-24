using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class SIMs
{
    public long SIMId { get; set; }

    public int SimProviderId { get; set; }

    public long MainCityId { get; set; }

    public string? AccountNo { get; set; }

    public string? SerialNo { get; set; }

    public string? Date { get; set; }

    public int? iDate { get; set; }

    public string? PersonalContact { get; set; }

    public long? MobileNo { get; set; }

    public string? NewSerialNo { get; set; }

    public virtual MainCities MainCity { get; set; } = null!;

    public virtual SIMProviders SimProvider { get; set; } = null!;

    public virtual ICollection<Terminals> Terminals { get; set; } = new List<Terminals>();
}
