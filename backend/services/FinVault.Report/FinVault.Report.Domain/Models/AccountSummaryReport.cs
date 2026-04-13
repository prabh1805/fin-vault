namespace FinVault.Report.Domain.Models;

public record AccountSummaryReport(
    int TotalAccounts,
    Dictionary<string, int> AccountsByType,
    int KycPendingCount);
