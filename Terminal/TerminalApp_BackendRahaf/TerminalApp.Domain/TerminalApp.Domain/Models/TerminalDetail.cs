using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class TerminalDetail
{
    public int Id { get; set; }

    public int TerminalId { get; set; }

    public long? TerminalId16 { get; set; }

    public string? TerminalSn { get; set; }

    public string? SimSn { get; set; }

    public string? TerminalType { get; set; }

    public string? MadaVer { get; set; }

    public string? ArchiveServiceVer { get; set; }

    public string? Apn { get; set; }

    public string? Nsp { get; set; }

    public string? BankId { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? UpdateDate { get; set; }

    public int? RetailerId { get; set; }

    public string? CrNumber { get; set; }

    public string? HeartbeatType { get; set; }
}
