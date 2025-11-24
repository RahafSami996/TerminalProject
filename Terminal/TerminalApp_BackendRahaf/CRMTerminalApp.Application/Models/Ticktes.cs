using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Ticktes
{
    public long TicketId { get; set; }

    public int TerminalId { get; set; }

    public int TicketTypeId { get; set; }

    public long RetailerId { get; set; }

    public int? TicketCreatedById { get; set; }

    public int TicketStatusId { get; set; }

    public long? TicketLastResponseId { get; set; }

    public long? IVRId { get; set; }

    public string? TicketContactBy { get; set; }

    public string? TicketContactName { get; set; }

    public string? TicketContactTelephone { get; set; }

    public string? TicketContactExtraTelephone { get; set; }

    public string? TicketPriority { get; set; }

    public bool? TicketIsTradeIn { get; set; }

    public string? TicketAssignDateTime { get; set; }

    public string? TicketCreateDateTime { get; set; }

    public int? iTicketCreateDate { get; set; }

    public string? TicketBankRequestNo { get; set; }

    public int? TicketOldTerminalId { get; set; }

    public string? TicketRemarks { get; set; }

    public bool? TicketIsSendSMS { get; set; }

    public bool? TicketShowInSLA { get; set; }

    public string? ClosedBy { get; set; }

    public long? EPOS_MSPTicketId { get; set; }

    public bool? isSendToFSS { get; set; }

    public string? oldTicketCreateDateTime { get; set; }

    public bool? UnderFLM { get; set; }

    public virtual ICollection<AymakanTickets> AymakanTickets { get; set; } = new List<AymakanTickets>();

    public virtual ICollection<BARQTickets> BARQTickets { get; set; } = new List<BARQTickets>();

    public virtual ICollection<EasierTickets> EasierTickets { get; set; } = new List<EasierTickets>();

    public virtual ICollection<FLMTickets> FLMTickets { get; set; } = new List<FLMTickets>();

    public virtual ICollection<ITS_Tickets> ITS_Tickets { get; set; } = new List<ITS_Tickets>();

    public virtual ICollection<OPALTickets> OPALTickets { get; set; } = new List<OPALTickets>();

    public virtual ICollection<PulledOutTerminals> PulledOutTerminals { get; set; } = new List<PulledOutTerminals>();

    public virtual ICollection<RequestTransfareTicket> RequestTransfareTicket { get; set; } = new List<RequestTransfareTicket>();

    public virtual Retailers Retailer { get; set; } = null!;

    public virtual ICollection<StoreImages> StoreImages { get; set; } = new List<StoreImages>();

    public virtual Terminals Terminal { get; set; } = null!;

    public virtual ICollection<TicketJobOrderDrafts> TicketJobOrderDrafts { get; set; } = new List<TicketJobOrderDrafts>();

    public virtual ICollection<TicketJobOrders> TicketJobOrders { get; set; } = new List<TicketJobOrders>();

    public virtual ICollection<TicketResponses> TicketResponses { get; set; } = new List<TicketResponses>();

    public virtual ICollection<TicketResponsesLocation> TicketResponsesLocation { get; set; } = new List<TicketResponsesLocation>();

    public virtual ICollection<TicketSMSSends> TicketSMSSends { get; set; } = new List<TicketSMSSends>();

    public virtual ICollection<TicketSpareParts> TicketSpareParts { get; set; } = new List<TicketSpareParts>();

    public virtual TicketStatuses TicketStatus { get; set; } = null!;

    public virtual TicketTypes TicketType { get; set; } = null!;

    public virtual ICollection<TicketsCallBack> TicketsCallBack { get; set; } = new List<TicketsCallBack>();

    public virtual ICollection<TicketsLocation> TicketsLocation { get; set; } = new List<TicketsLocation>();

    public virtual ICollection<WasslTickets> WasslTickets { get; set; } = new List<WasslTickets>();
}
