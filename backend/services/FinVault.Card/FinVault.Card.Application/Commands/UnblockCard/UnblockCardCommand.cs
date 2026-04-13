using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Commands.UnblockCard;

public record UnblockCardCommand(Guid CardId) : IRequest<CardDto>;
