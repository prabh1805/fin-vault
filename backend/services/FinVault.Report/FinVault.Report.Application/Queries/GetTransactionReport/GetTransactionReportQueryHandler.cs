using FinVault.Report.Application.DTOs;
using FinVault.Report.Application.Interfaces;
using MediatR;

namespace FinVault.Report.Application.Queries.GetTransactionReport;

public class GetTransactionReportQueryHandler(ITransactionServiceClient transactionClient, ICacheService cache)
    : IRequestHandler<GetTransactionReportQuery, TransactionReportDto>
{
    private const string CacheKeyPrefix = "report:transaction";

    public async Task<TransactionReportDto> Handle(GetTransactionReportQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyPrefix}:{request.DateFrom:yyyyMMdd}:{request.DateTo:yyyyMMdd}";
        var cached = await cache.GetAsync<TransactionReportDto>(cacheKey, cancellationToken);
        if (cached is not null) return cached;

        var result = await transactionClient.GetTransactionReportAsync(request.DateFrom, request.DateTo, cancellationToken);
        await cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(10), cancellationToken);
        return result;
    }
}
