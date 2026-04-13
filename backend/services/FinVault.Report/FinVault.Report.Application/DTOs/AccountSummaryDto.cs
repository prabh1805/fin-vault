namespace FinVault.Report.Application.DTOs;

public record AccountSummaryDto(
    int TotalAccounts,
    Dictionary<string, int> AccountsByType,
    int KycPendingCount);
