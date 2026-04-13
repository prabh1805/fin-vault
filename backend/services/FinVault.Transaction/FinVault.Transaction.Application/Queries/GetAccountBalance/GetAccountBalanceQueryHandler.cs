using FinVault.Transaction.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Queries.GetAccountBalance;

public class GetAccountBalanceQueryHandler(ITransactionDbContext db, ICacheService cache)
    : IRequestHandler<GetAccountBalanceQuery, decimal>
{
    public async Task<decimal> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"balance:{request.AccountId}";
        var cached = await cache.GetAsync<decimal?>(cacheKey, cancellationToken);

        if (cached.HasValue)
            return cached.Value;

        var lastEntry = await db.LedgerEntries
            .Where(e => e.AccountId == request.AccountId)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var balance = lastEntry?.BalanceAfter ?? 0m;

        await cache.SetAsync(cacheKey, balance, TimeSpan.FromMinutes(5), cancellationToken);

        return balance;
    }
}
