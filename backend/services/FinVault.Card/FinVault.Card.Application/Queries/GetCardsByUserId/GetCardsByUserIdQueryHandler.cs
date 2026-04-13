using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Queries.GetCardsByUserId;

public class GetCardsByUserIdQueryHandler(ICardDbContext db)
    : IRequestHandler<GetCardsByUserIdQuery, List<CardDto>>
{
    public async Task<List<CardDto>> Handle(GetCardsByUserIdQuery request, CancellationToken cancellationToken)
    {
        return await db.Cards
            .Where(c => c.UserId == request.UserId)
            .Select(c => new CardDto(
                c.Id, c.AccountId, c.UserId, c.MaskedNumber,
                c.CardType, c.Status, c.DailySpendingLimit,
                c.CreditLimit, c.ExpiryDate, c.IssuedAt))
            .ToListAsync(cancellationToken);
    }
}
