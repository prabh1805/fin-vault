namespace FinVault.Report.Application.DTOs;

public record LoanPortfolioDto(
    decimal TotalDisbursed,
    int ActiveLoans,
    int NpaCount,
    decimal CollectionsDue);
