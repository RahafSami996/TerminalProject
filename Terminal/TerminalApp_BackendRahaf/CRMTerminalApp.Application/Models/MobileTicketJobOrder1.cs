using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MobileTicketJobOrder1
{
    public int Id { get; set; }

    public long? TicketId { get; set; }

    public string? JobOrderFilePath { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreateDateTime { get; set; }

    public bool? isDeleted { get; set; }
}
