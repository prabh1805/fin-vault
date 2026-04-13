using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Queries.GetCardTransactions;

public class GetCardTransactionsQueryHandler(ICardDbContext db)
    : IRequestHandler<GetCardTransactionsQuery, List<CardTransactionDto>>
{
    public async Task<List<CardTransactionDto>> Handle(GetCardTransactionsQuery request, CancellationToken cancellationToken)
    {
        return await db.CardTransactions
            .Where(t => t.CardId == request.CardId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new CardTransactionDto(
                t.Id, t.CardId, t.Amount,
                t.MerchantName, t.Status, t.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
