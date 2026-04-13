namespace FinVault.Report.Domain.Models;

public record LoanPortfolioReport(
    decimal TotalDisbursed,
    int ActiveLoans,
    int NpaCount,
    decimal CollectionsDue);
