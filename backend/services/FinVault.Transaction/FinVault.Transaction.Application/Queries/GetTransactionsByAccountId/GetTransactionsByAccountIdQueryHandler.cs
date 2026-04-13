using FinVault.Transaction.Application.DTOs;
using FinVault.Transaction.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Transaction.Application.Queries.GetTransactionsByAccountId;

public class GetTransactionsByAccountIdQueryHandler(ITransactionDbContext db)
    : IRequestHandler<GetTransactionsByAccountIdQuery, PaginatedResult<TransactionDto>>
{
    public async Task<PaginatedResult<TransactionDto>> Handle(GetTransactionsByAccountIdQuery request, CancellationToken cancellationToken)
    {
        var query = db.Transactions.Where(t => t.AccountId == request.AccountId);

        if (request.DateFrom.HasValue)
            query = query.Where(t => t.CreatedAt >= request.DateFrom.Value);

        if (request.DateTo.HasValue)
            query = query.Where(t => t.CreatedAt <= request.DateTo.Value);

        if (request.Type.HasValue)
            query = query.Where(t => t.Type == request.Type.Value);

        if (request.Status.HasValue)
            query = query.Where(t => t.Status == request.Status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TransactionDto(
                t.Id, t.AccountId, t.Type, t.Amount, t.Currency, t.Description,
                t.Status, t.IdempotencyKey, t.ReferenceNumber, t.DestinationAccountId,
                t.CreatedAt, t.CompletedAt))
            .ToListAsync(cancellationToken);

        return new PaginatedResult<TransactionDto>(items, totalCount, request.Page, request.PageSize);
    }
}
