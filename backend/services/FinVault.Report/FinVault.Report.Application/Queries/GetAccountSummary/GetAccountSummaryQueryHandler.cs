using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using MediatR;

namespace FinVault.Report.Application.Queries.GetAccountSummary;

public class GetAccountSummaryQueryHandler(IAccountServiceClient accountClient, ICacheService cache)
    : IRequestHandler<GetAccountSummaryQuery, AccountSummaryDto>
{
    private const string CacheKey = "report:account-summary";

    public async Task<AccountSummaryDto> Handle(GetAccountSummaryQuery request, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync<AccountSummaryDto>(CacheKey, cancellationToken);
        if (cached is not null) return cached;

        var result = await accountClient.GetAccountSummaryAsync(cancellationToken);
        await cache.SetAsync(CacheKey, result, TimeSpan.FromMinutes(10), cancellationToken);
        return result;
    }
}
