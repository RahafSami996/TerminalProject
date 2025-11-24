using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class TicketJobOrderDrafts
{
    public int Id { get; set; }

    public int userId { get; set; }

    public long TicketId { get; set; }

    public string RequestType { get; set; } = null!;

    public int TerminalID { get; set; }

    public string? TerminalSerialNo { get; set; }

    public string? SimSN { get; set; }

    public int? SimProviderId { get; set; }

    public int? ConnectionTypeId { get; set; }

    public int? NetworkProviderId { get; set; }

    public int? TerminalTypeId { get; set; }

    public int? SoftwareVersionId { get; set; }

    public string? BankName { get; set; }

    public string? Date { get; set; }

    public string? Time { get; set; }

    public string? RetailerName { get; set; }

    public long? CityId { get; set; }

    public string? TelephoneNo { get; set; }

    public string? FullAddress { get; set; }

    public bool mada_cashier { get; set; }

    public bool mada_Door_sticker { get; set; }

    public bool mada_VISA_MC_cashier { get; set; }

    public bool mada_VISA_MC_Door_sticker { get; set; }

    public bool mada_VISA_MC_AMEX_Door_sticker { get; set; }

    public bool mada_atheer_cashier { get; set; }

    public bool mada_naqd_atheer_cashier { get; set; }

    public bool mada_naqd_cashier { get; set; }

    public bool mada_naqd_VISA_MC_cashier { get; set; }

    public bool mada_atheer_VISA_MC_cashier { get; set; }

    public bool mada_naqd_atheer_VISA_MC_cashier { get; set; }

    public bool Mada_naqd_VISA_MC_AMEX_cashier { get; set; }

    public bool mada_atheer_VISA_MC_AMEX_cashier { get; set; }

    public bool mada_naqd_atheer_VISA_MC_AMEX_cashier { get; set; }

    public bool PerformedTraining { get; set; }

    public bool Supply_the_Bank_with_Sticker { get; set; }

    public bool Terminal_is_in_Good_Condition { get; set; }

    public string? EngineerReport { get; set; }

    public string? RetailersNotes { get; set; }

    public string? ClientName { get; set; }

    public string? EngineerName { get; set; }

    public string? ClientMobile { get; set; }

    public bool isDeleted { get; set; }

    public int? TicketTypeId { get; set; }

    public string? ServiceLevel { get; set; }

    public virtual MainCities? City { get; set; }

    public virtual ConnectionTypes? ConnectionType { get; set; }

    public virtual NetworkProviders? NetworkProvider { get; set; }

    public virtual SIMProviders? SimProvider { get; set; }

    public virtual SoftwareVersions? SoftwareVersion { get; set; }

    public virtual TerminalTypes? TerminalType { get; set; }

    public virtual Ticktes Ticket { get; set; } = null!;

    public virtual TicketTypes? TicketType { get; set; }

    public virtual Users user { get; set; } = null!;
}
