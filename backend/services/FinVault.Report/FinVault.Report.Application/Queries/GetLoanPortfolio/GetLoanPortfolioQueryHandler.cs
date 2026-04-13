using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using MediatR;

namespace FinVault.Report.Application.Queries.GetLoanPortfolio;

public class GetLoanPortfolioQueryHandler(ILoanServiceClient loanClient, ICacheService cache)
    : IRequestHandler<GetLoanPortfolioQuery, LoanPortfolioDto>
{
    private const string CacheKey = "report:loan-portfolio";

    public async Task<LoanPortfolioDto> Handle(GetLoanPortfolioQuery request, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync<LoanPortfolioDto>(CacheKey, cancellationToken);
        if (cached is not null) return cached;

        var result = await loanClient.GetLoanPortfolioAsync(cancellationToken);
        await cache.SetAsync(CacheKey, result, TimeSpan.FromMinutes(10), cancellationToken);
        return result;
    }
}
