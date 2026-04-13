using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Queries.GetCardById;

public class GetCardByIdQueryHandler(ICardDbContext db)
    : IRequestHandler<GetCardByIdQuery, CardDto>
{
    public async Task<CardDto> Handle(GetCardByIdQuery request, CancellationToken cancellationToken)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Card not found.");

        return new CardDto(
            card.Id, card.AccountId, card.UserId, card.MaskedNumber,
            card.CardType, card.Status, card.DailySpendingLimit,
            card.CreditLimit, card.ExpiryDate, card.IssuedAt);
    }
}
