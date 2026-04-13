using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using FinVault.Card.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Commands.UnblockCard;

public class UnblockCardCommandHandler(ICardDbContext db)
    : IRequestHandler<UnblockCardCommand, CardDto>
{
    public async Task<CardDto> Handle(UnblockCardCommand request, CancellationToken cancellationToken)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == request.CardId, cancellationToken)
            ?? throw new KeyNotFoundException("Card not found.");

        if (card.Status != CardStatus.Blocked)
            throw new InvalidOperationException("Card is not blocked.");

        card.Status = CardStatus.Active;
        await db.SaveChangesAsync(cancellationToken);

        return new CardDto(
            card.Id, card.AccountId, card.UserId, card.MaskedNumber,
            card.CardType, card.Status, card.DailySpendingLimit,
            card.CreditLimit, card.ExpiryDate, card.IssuedAt);
    }
}
