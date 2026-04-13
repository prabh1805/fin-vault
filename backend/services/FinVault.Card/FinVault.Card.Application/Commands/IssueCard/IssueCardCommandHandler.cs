using FinVault.Card.Application.DTOs;
using FinVault.Card.Application.Interfaces;
using MediatR;

namespace FinVault.Card.Application.Commands.IssueCard;

public class IssueCardCommandHandler(ICardDbContext db, IEventPublisher events)
    : IRequestHandler<IssueCardCommand, CardDto>
{
    public async Task<CardDto> Handle(IssueCardCommand request, CancellationToken cancellationToken)
    {
        var rawNumber = Domain.Entities.Card.GenerateCardNumber();

        var card = new Domain.Entities.Card
        {
            AccountId = request.AccountId,
            UserId = request.UserId,
            CardNumber = Domain.Entities.Card.HashCardNumber(rawNumber),
            MaskedNumber = Domain.Entities.Card.MaskCardNumber(rawNumber),
            CardType = request.CardType,
            DailySpendingLimit = request.DailySpendingLimit,
            CreditLimit = request.CreditLimit,
            ExpiryDate = DateTime.UtcNow.AddYears(5)
        };

        db.Cards.Add(card);
        await db.SaveChangesAsync(cancellationToken);

        await events.PublishAsync("card.issued", new
        {
            card.Id,
            card.AccountId,
            card.UserId,
            card.MaskedNumber,
            CardType = card.CardType.ToString(),
            card.IssuedAt
        }, cancellationToken);

        return new CardDto(
            card.Id, card.AccountId, card.UserId, card.MaskedNumber,
            card.CardType, card.Status, card.DailySpendingLimit,
            card.CreditLimit, card.ExpiryDate, card.IssuedAt);
    }
}
