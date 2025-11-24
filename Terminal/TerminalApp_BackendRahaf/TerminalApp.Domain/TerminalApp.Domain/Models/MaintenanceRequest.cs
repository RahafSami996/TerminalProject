using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MaintenanceRequest
{
    public int Id { get; set; }

    public long TerminalId { get; set; }

    public int TicketTypeId { get; set; }

    public string? TicketTypeName { get; set; }

    public int? PaperQuantity { get; set; }

    public string? ContactName { get; set; }

    public string? ContactNumber { get; set; }

    public string? ContactEmail { get; set; }

    public string? CreatedDate { get; set; }

    public long? ICreatedDate { get; set; }

    public int? TicketStatusId { get; set; }

    public string? ReminderDate { get; set; }

    public long? IReminderDate { get; set; }

    public bool? ReminderFlag { get; set; }

    public int UserId { get; set; }

    public int RetailerId { get; set; }

    public long TicketId { get; set; }

    public string? LastResponse { get; set; }

    public string? LastResponseDate { get; set; }

    public long? ILastResponseDate { get; set; }

    public int LevelId { get; set; }

    public virtual Level Level { get; set; } = null!;

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual TicketStatus? TicketStatus { get; set; }
}
