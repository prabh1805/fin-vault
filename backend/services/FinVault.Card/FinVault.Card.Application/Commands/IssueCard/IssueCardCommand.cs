using FinVault.Card.Application.DTOs;
using FinVault.Card.Domain.Enums;
using MediatR;

namespace FinVault.Card.Application.Commands.IssueCard;

public record IssueCardCommand(
    Guid AccountId,
    Guid UserId,
    CardType CardType,
    decimal DailySpendingLimit,
    decimal? CreditLimit) : IRequest<CardDto>;
