using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Commands.BlockCard;

public record BlockCardCommand(Guid CardId) : IRequest<CardDto>;
