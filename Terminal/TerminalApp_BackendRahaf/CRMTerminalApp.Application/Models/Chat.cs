using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Chat
{
    public int Id { get; set; }

    public long? ChatRoomId { get; set; }

    public string? SendBy { get; set; }

    public string? Message { get; set; }
}
