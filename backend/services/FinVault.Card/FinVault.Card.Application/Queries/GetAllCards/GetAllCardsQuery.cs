using FinVault.Card.Application.DTOs;
using FinVault.Card.Domain.Enums;
using MediatR;

namespace FinVault.Card.Application.Queries.GetAllCards;

public record GetAllCardsQuery(CardStatus? Status = null) : IRequest<List<CardDto>>;
