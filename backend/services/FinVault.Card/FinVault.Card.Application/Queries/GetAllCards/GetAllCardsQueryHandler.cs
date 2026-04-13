using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Queries.GetAllCards;

public class GetAllCardsQueryHandler(ICardDbContext db)
    : IRequestHandler<GetAllCardsQuery, List<CardDto>>
{
    public async Task<List<CardDto>> Handle(GetAllCardsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Cards.AsQueryable();

        if (request.Status.HasValue)
            query = query.Where(c => c.Status == request.Status.Value);

        return await query
            .Select(c => new CardDto(
                c.Id, c.AccountId, c.UserId, c.MaskedNumber,
                c.CardType, c.Status, c.DailySpendingLimit,
                c.CreditLimit, c.ExpiryDate, c.IssuedAt))
            .ToListAsync(cancellationToken);
    }
}
