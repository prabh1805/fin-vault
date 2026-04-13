namespace FinVault.Report.Application.DTOs;

public record TransactionReportDto(
    int TotalVolume,
    decimal TotalValue,
    Dictionary<string, decimal> BreakdownByType);
