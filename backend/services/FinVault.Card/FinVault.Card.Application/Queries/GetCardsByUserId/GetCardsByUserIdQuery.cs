using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Queries.GetCardsByUserId;

public record GetCardsByUserIdQuery(Guid UserId) : IRequest<List<CardDto>>;
