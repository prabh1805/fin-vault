namespace FinVault.Report.Domain.Models;

public record TransactionReport(
    int TotalVolume,
    decimal TotalValue,
    Dictionary<string, decimal> BreakdownByType);
