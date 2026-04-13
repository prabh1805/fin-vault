using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Queries.GetCardsByAccountId;

public record GetCardsByAccountIdQuery(Guid AccountId) : IRequest<List<CardDto>>;
