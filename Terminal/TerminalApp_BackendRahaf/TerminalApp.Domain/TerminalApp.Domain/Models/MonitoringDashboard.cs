using System;
using System.Collections.Generic;

namespace TerminalApp.Domain.TerminalApp.Domain.Models;

public partial class MonitoringDashboard
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public string AspUserId { get; set; } = null!;

    public long? AllTerminals { get; set; }

    public long? ActiveTerminalsLast30Days { get; set; }

    public long? ActiveTerminalsLast60Days { get; set; }

    public long? AvailableTerminalsInPortal { get; set; }

    public long? TransactionsReceivedNow { get; set; }

    public long? InQueueTransactions { get; set; }

    public long? InProgressTransactions { get; set; }

    public long? AllPendingTransactions { get; set; }

    public string? LastProcessedTransactionDateTime { get; set; }

    public string? DelayedTime { get; set; }

    public long? HandeldTransactionsThisMonth { get; set; }

    public long? HandeldTransactionsPreviousMonth { get; set; }

    public long? HandeldTransactionsbefore2Months { get; set; }

    public long? InQueueReconciliations { get; set; }

    public long? InProgressReconciliations { get; set; }

    public long? InProgressVipreconciliations { get; set; }

    public long? HandeldReconciliationsThisMonth { get; set; }

    public long? HandeldReconciliationsPreviousMonth { get; set; }

    public long? HandeldReconciliationsbefore2Months { get; set; }

    public string? TerminalsUpdateDateTime { get; set; }

    public long? ITerminalsUpdateDateTime { get; set; }

    public string? TransactionsUpdateDateTime { get; set; }

    public long? ITransactionsUpdateDateTime { get; set; }

    public string? HandeldTransactionsUpdateDateTime { get; set; }

    public long? IHandeldTransactionsUpdateDateTime { get; set; }

    public string? ReconciliationsUpdateDateTime { get; set; }

    public long? IReconciliationsUpdateDateTime { get; set; }

    public string? HandeldReconciliationsUpdateDateTime { get; set; }

    public long? IHandeldReconciliationsUpdateDateTime { get; set; }
}
