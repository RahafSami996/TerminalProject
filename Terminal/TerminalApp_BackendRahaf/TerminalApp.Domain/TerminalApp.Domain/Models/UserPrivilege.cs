using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class UserPrivilege
{
    public int Id { get; set; }

    public int RetailerId { get; set; }

    public int UserId { get; set; }

    public bool? DashboardPage { get; set; }

    public bool? TransactionPage { get; set; }

    public bool? ReconciliationPage { get; set; }

    public bool? BankSettlement { get; set; }

    public bool? ReportPage { get; set; }

    public bool? MaintenancePage { get; set; }

    public bool? MobileApp { get; set; }

    public bool? AllowEditLevel { get; set; }

    public bool? BankAccountsPage { get; set; }

    public bool? BranchesPage { get; set; }

    public bool? OurServicesPage { get; set; }

    public bool? TerminalPage { get; set; }

    public bool? HelpDeskTerminalsPage { get; set; }

    public bool? TerminalConfigurationIntegration { get; set; }

    public bool? TerminalConfigurationOther { get; set; }

    public bool? WebApp { get; set; }

    public bool? DatabaseMaintenanceQueriesPage { get; set; }

    public bool? ValidateTerminalsIdPage { get; set; }

    public bool? HelpDeskValidationPage { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
