using FinVault.Card.Application.DTOs;
using MediatR;

namespace FinVault.Card.Application.Queries.GetCardTransactions;

public record GetCardTransactionsQuery(Guid CardId) : IRequest<List<CardTransactionDto>>;
