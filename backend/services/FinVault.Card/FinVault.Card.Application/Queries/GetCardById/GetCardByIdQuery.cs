using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Queries.GetCardById;

public record GetCardByIdQuery(Guid Id) : IRequest<CardDto>;
