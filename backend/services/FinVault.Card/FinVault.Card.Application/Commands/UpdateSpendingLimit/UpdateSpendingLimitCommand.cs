using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Commands.UpdateSpendingLimit;

public record UpdateSpendingLimitCommand(Guid CardId, decimal NewLimit) : IRequest<CardDto>;
