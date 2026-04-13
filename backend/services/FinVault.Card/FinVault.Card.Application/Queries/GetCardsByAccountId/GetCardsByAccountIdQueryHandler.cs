using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Queries.GetCardsByAccountId;

public class GetCardsByAccountIdQueryHandler(ICardDbContext db)
    : IRequestHandler<GetCardsByAccountIdQuery, List<CardDto>>
{
    public async Task<List<CardDto>> Handle(GetCardsByAccountIdQuery request, CancellationToken cancellationToken)
    {
        return await db.Cards
            .Where(c => c.AccountId == request.AccountId)
            .Select(c => new CardDto(
                c.Id, c.AccountId, c.UserId, c.MaskedNumber,
                c.CardType, c.Status, c.DailySpendingLimit,
                c.CreditLimit, c.ExpiryDate, c.IssuedAt))
            .ToListAsync(cancellationToken);
    }
}
