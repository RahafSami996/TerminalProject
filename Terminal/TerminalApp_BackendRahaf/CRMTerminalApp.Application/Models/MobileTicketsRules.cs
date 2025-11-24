using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class MobileTicketsRules
{
    public int Id { get; set; }

    public int? NetworkProviderId { get; set; }

    public int? TerminalTypeIsPax { get; set; }

    public int? TicketTypeId { get; set; }

    public int? QRRequired { get; set; }

    public int? JORequired { get; set; }

    public int? UpdateLocationRequired { get; set; }

    public int? RequiredTerminalImagesCount { get; set; }

    public int? AlwaysUpdateTerminalImages { get; set; }

    public int? TerminalImagesExpiryTimeInMonths { get; set; }

    public int? AlowSupportDoneByPhone { get; set; }
}
