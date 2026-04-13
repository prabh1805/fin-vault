using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Commands.UpdateSpendingLimit;

public class UpdateSpendingLimitCommandHandler(ICardDbContext db)
    : IRequestHandler<UpdateSpendingLimitCommand, CardDto>
{
    public async Task<CardDto> Handle(UpdateSpendingLimitCommand request, CancellationToken cancellationToken)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == request.CardId, cancellationToken)
            ?? throw new KeyNotFoundException("Card not found.");

        card.DailySpendingLimit = request.NewLimit;
        await db.SaveChangesAsync(cancellationToken);

        return new CardDto(
            card.Id, card.AccountId, card.UserId, card.MaskedNumber,
            card.CardType, card.Status, card.DailySpendingLimit,
            card.CreditLimit, card.ExpiryDate, card.IssuedAt);
    }
}
