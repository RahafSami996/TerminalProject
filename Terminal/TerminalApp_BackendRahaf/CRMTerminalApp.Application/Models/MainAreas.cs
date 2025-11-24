using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MainAreas
{
    public long MainAreaId { get; set; }

    public string? MainAreaName { get; set; }

    public long MainCityId { get; set; }

    public int? SLA_AreaId { get; set; }

    public bool? isHidden { get; set; }

    public bool? isMain { get; set; }

    public string? SLA_Name { get; set; }

    public bool? OpenPaperTicketWithAyMakan { get; set; }

    public virtual MainCities MainCity { get; set; } = null!;

    public virtual ICollection<MapPolygon> MapPolygon { get; set; } = new List<MapPolygon>();

    public virtual ICollection<ReportTemplate> ReportTemplate { get; set; } = new List<ReportTemplate>();

    public virtual ICollection<RequestTransfareTicket> RequestTransfareTicket { get; set; } = new List<RequestTransfareTicket>();

    public virtual ICollection<Retailers> Retailers { get; set; } = new List<Retailers>();

    public virtual SLA_Areas? SLA_Area { get; set; }

    public virtual ICollection<TechnicianTicketType> TechnicianTicketType { get; set; } = new List<TechnicianTicketType>();
}
