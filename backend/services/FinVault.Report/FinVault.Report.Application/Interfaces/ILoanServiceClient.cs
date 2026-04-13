using FinVault.Report.Application.DTOs;

namespace FinVault.Report.Application.Interfaces;

public interface ILoanServiceClient
{
    Task<LoanPortfolioDto> GetLoanPortfolioAsync(CancellationToken cancellationToken = default);
}
