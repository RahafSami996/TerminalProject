using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class AymakanResponsesOldd
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Status { get; set; }

    public string? Description { get; set; }

    public int? TicketResponseId { get; set; }

    public bool? isHidden { get; set; }

    public virtual Responses? TicketResponse { get; set; }
}
