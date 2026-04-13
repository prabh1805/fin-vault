using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using FinVault.Card.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Card.Application.Commands.BlockCard;

public class BlockCardCommandHandler(ICardDbContext db)
    : IRequestHandler<BlockCardCommand, CardDto>
{
    public async Task<CardDto> Handle(BlockCardCommand request, CancellationToken cancellationToken)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == request.CardId, cancellationToken)
            ?? throw new KeyNotFoundException("Card not found.");

        if (card.Status == CardStatus.Blocked)
            throw new InvalidOperationException("Card is already blocked.");

        card.Status = CardStatus.Blocked;
        await db.SaveChangesAsync(cancellationToken);

        return new CardDto(
            card.Id, card.AccountId, card.UserId, card.MaskedNumber,
            card.CardType, card.Status, card.DailySpendingLimit,
            card.CreditLimit, card.ExpiryDate, card.IssuedAt);
    }
}
