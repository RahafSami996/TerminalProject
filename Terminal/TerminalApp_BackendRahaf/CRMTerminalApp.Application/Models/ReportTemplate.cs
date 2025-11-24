using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class ReportTemplate
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string TemplateName { get; set; } = null!;

    public string ReportName { get; set; } = null!;

    public string? FromDate { get; set; }

    public string? ToDate { get; set; }

    public int? TicketTypeId { get; set; }

    public bool? SeperateSheet { get; set; }

    public int? DateBy { get; set; }

    public string? CreateDate { get; set; }

    public bool isDeleted { get; set; }

    public bool ClearTechniciansList { get; set; }

    public bool IncludeNeoleapUsers { get; set; }

    public long? LocationId { get; set; }

    public long? CityId { get; set; }

    public long? AreaId { get; set; }

    public bool? RamadanTiming { get; set; }

    public bool? shortCloseReport { get; set; }

    public string? SANID { get; set; }

    public bool? terminalIsActive { get; set; }

    public int? softwareVersionId { get; set; }

    public int? terminalTypeId { get; set; }

    public int? stockOnly { get; set; }

    public virtual MainAreas? Area { get; set; }

    public virtual MainCities? City { get; set; }

    public virtual MainLocations? Location { get; set; }

    public virtual ICollection<ReportTemplateValue> ReportTemplateValue { get; set; } = new List<ReportTemplateValue>();

    public virtual TicketTypes? TicketType { get; set; }

    public virtual Users User { get; set; } = null!;
}
